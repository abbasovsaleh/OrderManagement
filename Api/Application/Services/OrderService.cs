namespace QuickBite.Api.Application.Services;

/// <summary>Validates orders, applies pricing rules, and enforces order ownership/status rules.</summary>
public class OrderService(IAppRepository repository) : IOrderService
{
    /// <summary>Validates each customization, prices the full order, and saves snapshots atomically.</summary>
    public async Task<Order> Create(Guid userId, CreateOrderDto dto, CancellationToken ct)
    {
        if (dto.Items.Count == 0)
            throw new InvalidOperationException("Sifariş boş ola bilməz.");
        if (dto.OrderType == OrderType.Delivery && string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            throw new InvalidOperationException("Çatdırılma ünvanı tələb olunur.");

        await using var transaction = await repository.BeginTransactionAsync(ct);
        var order = new Order
        {
            UserId = userId,
            OrderType = dto.OrderType,
            DeliveryAddress = dto.OrderType == OrderType.Delivery ? dto.DeliveryAddress!.Trim() : null
        };

        foreach (var requestedItem in dto.Items)
        {
            if (requestedItem.Quantity <= 0)
                throw new InvalidOperationException("Miqdar müsbət olmalıdır.");

            var product = await repository.Query<Product>()
                .Include(x => x.Category)
                .Include(x => x.Ingredients)
                .ThenInclude(x => x.Ingredient)
                .SingleOrDefaultAsync(x => x.Id == requestedItem.ProductId, ct);

            if (product is null)
                throw new KeyNotFoundException("Məhsul tapılmadı.");
            if (!product.IsActive || !product.Category!.IsActive)
                throw new InvalidOperationException("Məhsul və ya kateqoriya deaktivdir.");

            var removedIds = requestedItem.RemovedIngredients ?? [];
            var addedIds = requestedItem.AddedIngredients ?? [];
            ValidateNoDuplicateIngredientSelections(removedIds, addedIds);

            var unitPrice = product.BasePrice;
            var ingredientSnapshots = new List<OrderItemIngredient>();
            AddRemovedIngredients(product, removedIds, ingredientSnapshots, ref unitPrice);
            AddExtraIngredients(product, addedIds, ingredientSnapshots, ref unitPrice);

            if (product.Ingredients.Any(x => x.IsRequired && !x.Ingredient!.IsActive))
                throw new InvalidOperationException("Məhsulun məcburi ingredient-i aktiv deyil.");
            if (unitPrice < 0)
                throw new InvalidOperationException("Məhsulun yekun qiyməti sıfırdan aşağı ola bilməz.");

            var item = new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = unitPrice,
                Quantity = requestedItem.Quantity,
                TotalPrice = unitPrice * requestedItem.Quantity,
                Ingredients = ingredientSnapshots
            };
            order.Items.Add(item);
            order.Subtotal += item.TotalPrice;
        }

        ApplyDiscountAndDeliveryFee(order);
        await repository.AddAsync(order, ct);
        await repository.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return order;
    }

    /// <summary>Checks legal ingredient selections for one product unit.</summary>
    private static void ValidateNoDuplicateIngredientSelections(List<Guid> removedIds, List<Guid> addedIds)
    {
        if (removedIds.Distinct().Count() != removedIds.Count ||
            addedIds.Distinct().Count() != addedIds.Count ||
            removedIds.Intersect(addedIds).Any())
            throw new InvalidOperationException("Ingredient seçimləri təkrarlana bilməz.");
    }

    /// <summary>Removes permitted default ingredients and captures their price snapshots.</summary>
    private static void AddRemovedIngredients(Product product, List<Guid> ids,
        List<OrderItemIngredient> snapshots, ref decimal price)
    {
        foreach (var id in ids)
        {
            var productIngredient = product.Ingredients.SingleOrDefault(x => x.IngredientId == id);
            if (productIngredient is null || !productIngredient.IsDefault ||
                !productIngredient.IsRemovable || productIngredient.IsRequired ||
                !productIngredient.Ingredient!.IsActive)
                throw new InvalidOperationException("Bu ingredient məhsuldan çıxarıla bilməz.");

            price -= productIngredient.Price;
            snapshots.Add(new OrderItemIngredient
            {
                IngredientId = id,
                IngredientName = productIngredient.Ingredient.Name,
                PriceDifference = -productIngredient.Price,
                IsAdded = false
            });
        }
    }

    /// <summary>Adds permitted active ingredients and captures their price snapshots.</summary>
    private static void AddExtraIngredients(Product product, List<Guid> ids,
        List<OrderItemIngredient> snapshots, ref decimal price)
    {
        foreach (var id in ids)
        {
            var productIngredient = product.Ingredients.SingleOrDefault(x => x.IngredientId == id);
            if (productIngredient is null || productIngredient.IsDefault || !productIngredient.Ingredient!.IsActive)
                throw new InvalidOperationException("Bu ingredient məhsula əlavə edilə bilməz.");

            price += productIngredient.Price;
            snapshots.Add(new OrderItemIngredient
            {
                IngredientId = id,
                IngredientName = productIngredient.Ingredient.Name,
                PriceDifference = productIngredient.Price,
                IsAdded = true
            });
        }
    }

    /// <summary>Calculates discount, delivery fee, and total using the required thresholds.</summary>
    private static void ApplyDiscountAndDeliveryFee(Order order)
    {
        order.DiscountPercentage = order.Subtotal >= 50 ? 15 : order.Subtotal >= 30 ? 10 : 0;
        order.DiscountAmount = Math.Round(order.Subtotal * order.DiscountPercentage / 100, 2);
        order.DeliveryFee = order.OrderType == OrderType.Delivery && order.Subtotal < 50 ? 2.50m : 0;
        order.TotalAmount = Math.Round(order.Subtotal - order.DiscountAmount + order.DeliveryFee, 2);
    }

    /// <summary>Checks legal order progression before storing a status change.</summary>
    public async Task ChangeStatus(Guid id, OrderStatus next, CancellationToken ct)
    {
        var order = await repository.Query<Order>(tracking: true)
            .SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException("Sifariş tapılmadı.");

        var isValidTransition = order.Status switch
        {
            OrderStatus.Pending => next is OrderStatus.Confirmed or OrderStatus.Cancelled,
            OrderStatus.Confirmed => next is OrderStatus.Preparing or OrderStatus.Cancelled,
            OrderStatus.Preparing => next == OrderStatus.Ready,
            OrderStatus.Ready => next == OrderStatus.Completed,
            _ => false
        };
        if (!isValidTransition)
            throw new InvalidOperationException("Bu status keçidi icazəli deyil.");

        order.Status = next;
        await repository.SaveChangesAsync(ct);
    }

    /// <summary>Allows a customer to cancel only their pending order.</summary>
    public async Task Cancel(Guid userId, Guid id, CancellationToken ct)
    {
        var order = await repository.Query<Order>(tracking: true)
            .SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct)
            ?? throw new KeyNotFoundException("Sifariş tapılmadı.");
        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException("Yalnız Pending sifariş ləğv edilə bilər.");

        order.Status = OrderStatus.Cancelled;
        await repository.SaveChangesAsync(ct);
    }

    /// <summary>Returns orders filtered by ownership and optional administrative filters.</summary>
    public async Task<List<OrderListDto>> GetOrders(Guid? userId, DateTime? from, DateTime? to,
        OrderStatus? status, OrderType? type, CancellationToken ct)
    {
        var query = repository.Query<Order>().AsQueryable();
        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId);
        if (from.HasValue)
            query = query.Where(x => x.CreatedAt >= from.Value.ToUniversalTime());
        if (to.HasValue)
            query = query.Where(x => x.CreatedAt <= to.Value.ToUniversalTime());
        if (status.HasValue)
            query = query.Where(x => x.Status == status);
        if (type.HasValue)
            query = query.Where(x => x.OrderType == type);

        return await query.OrderByDescending(x => x.CreatedAt)
            .Select(x => new OrderListDto(x.Id, x.OrderType, x.Status, x.TotalAmount, x.CreatedAt))
            .ToListAsync(ct);
    }

    /// <summary>Returns order detail while enforcing optional customer ownership.</summary>
    public async Task<OrderDetailDto?> GetDetails(Guid id, Guid? userId, CancellationToken ct)
    {
        var query = repository.Query<Order>()
            .Include(x => x.User)
            .Include(x => x.Items)
            .ThenInclude(x => x.Ingredients)
            .Where(x => x.Id == id);
        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId);

        var order = await query.SingleOrDefaultAsync(ct);
        if (order is null)
            return null;

        var items = order.Items.Select(item => new OrderLineDto(
            item.ProductName,
            item.Quantity,
            item.UnitPrice,
            item.TotalPrice,
            item.Ingredients.Select(ingredient => new OrderIngredientDto(
                ingredient.IngredientName,
                ingredient.PriceDifference,
                ingredient.IsAdded)).ToList())).ToList();

        return new OrderDetailDto(order.Id, order.User!.FullName, order.User.Email,
            order.OrderType, order.DeliveryAddress, order.Status, order.CreatedAt,
            order.Subtotal, order.DiscountPercentage, order.DiscountAmount,
            order.DeliveryFee, order.TotalAmount, items);
    }
}
