namespace QuickBite.Api.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> Register(RegisterRequestDto request, CancellationToken cancellationToken);
    Task<AuthResponseDto?> Login(LoginRequestDto request, CancellationToken cancellationToken);
}

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetActive(bool includeInactive, CancellationToken cancellationToken);
    Task<CategoryResponseDto> Create(CategoryCreateDto request, CancellationToken cancellationToken);
    Task<CategoryResponseDto?> Update(Guid id, CategoryUpdateDto request, CancellationToken cancellationToken);
    Task<bool> Deactivate(Guid id, CancellationToken cancellationToken);
}

public interface IProductService
{
    Task<List<ProductResponseDto>> GetActive(Guid? categoryId, bool includeInactive, CancellationToken cancellationToken);
    Task<ProductDetailsResponseDto?> GetDetails(Guid id, bool includeInactive, CancellationToken cancellationToken);
    Task<ProductResponseDto> Create(ProductCreateDto request, CancellationToken cancellationToken);
    Task<ProductResponseDto?> Update(Guid id, ProductUpdateDto request, CancellationToken cancellationToken);
    Task<bool> SetIngredients(Guid id, List<ProductIngredientDto> ingredients, CancellationToken cancellationToken);
    Task<bool> Deactivate(Guid id, CancellationToken cancellationToken);
}

public interface IIngredientService
{
    Task<List<IngredientResponseDto>> GetAll(CancellationToken cancellationToken);
    Task<IngredientResponseDto> Create(IngredientDto request, CancellationToken cancellationToken);
    Task<IngredientResponseDto?> Update(Guid id, IngredientUpdateDto request, CancellationToken cancellationToken);
    Task<bool> Deactivate(Guid id, CancellationToken cancellationToken);
}

public interface IOrderService
{
    Task<Order> Create(Guid userId, CreateOrderDto request, CancellationToken cancellationToken);
    Task ChangeStatus(Guid id, OrderStatus nextStatus, CancellationToken cancellationToken);
    Task Cancel(Guid userId, Guid id, CancellationToken cancellationToken);
    Task<List<OrderListDto>> GetOrders(Guid? userId, DateTime? from, DateTime? to,
        OrderStatus? status, OrderType? type, CancellationToken cancellationToken);
    Task<OrderDetailDto?> GetDetails(Guid id, Guid? userId, CancellationToken cancellationToken);
}

public interface IReportService
{
    Task<SalesReportResponseDto> GetSales(DateTime from, DateTime to, CancellationToken cancellationToken);
    Task<List<BestSellingProductDto>> GetBestSellers(DateTime from, DateTime to, CancellationToken cancellationToken);
}
