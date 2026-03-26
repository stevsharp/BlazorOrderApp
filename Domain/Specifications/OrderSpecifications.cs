using BlazorOrderApp.Domain.Entities;

namespace BlazorOrderApp.Domain.Specifications;

public class OrdersWithItemsSpecification : BaseSpecification<Order>
{
    public OrdersWithItemsSpecification()
    {
        AddInclude(o => o.Items);
        ApplyOrderByDescending(o => o.OrderDate);
    }
}

public class OrderByIdWithItemsSpecification : BaseSpecification<Order>
{
    public OrderByIdWithItemsSpecification(int id)
    {
        AddCriteria(o => o.Id == id);
        AddInclude(o => o.Items);
    }
}

public class OrdersFilteredSpecification : BaseSpecification<Order>
{
    public OrdersFilteredSpecification(OrderFilterParams filter)
    {
        AddInclude(o => o.Items);

        AddCriteria(o =>
            (string.IsNullOrEmpty(filter.SearchTerm) ||
                o.OrderNumber.Contains(filter.SearchTerm) ||
                o.CustomerName.Contains(filter.SearchTerm) ||
                o.CustomerEmail.Contains(filter.SearchTerm)) &&
            (!filter.Status.HasValue || o.Status == filter.Status.Value) &&
            (!filter.FromDate.HasValue || o.OrderDate >= filter.FromDate.Value) &&
            (!filter.ToDate.HasValue || o.OrderDate <= filter.ToDate.Value));

        ApplyOrderByDescending(o => o.OrderDate);
        ApplyPaging((filter.Page - 1) * filter.PageSize, filter.PageSize);
    }
}

public class OrdersCountSpecification : BaseSpecification<Order>
{
    public OrdersCountSpecification(OrderFilterParams filter)
    {
        AddCriteria(o =>
            (string.IsNullOrEmpty(filter.SearchTerm) ||
                o.OrderNumber.Contains(filter.SearchTerm) ||
                o.CustomerName.Contains(filter.SearchTerm) ||
                o.CustomerEmail.Contains(filter.SearchTerm)) &&
            (!filter.Status.HasValue || o.Status == filter.Status.Value) &&
            (!filter.FromDate.HasValue || o.OrderDate >= filter.FromDate.Value) &&
            (!filter.ToDate.HasValue || o.OrderDate <= filter.ToDate.Value));
    }
}

public class OrderFilterParams
{
    public string? SearchTerm { get; set; }
    public OrderStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
