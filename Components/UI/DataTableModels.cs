using Microsoft.AspNetCore.Components;

namespace Components.UI
{
    public class DataTableColumn<TItem>
    {
        public string Key { get; set; } = string.Empty;
        public string Header { get; set; } = string.Empty;
        public bool Sortable { get; set; } = false;
        public RenderFragment<TItem>? Template { get; set; }
    }

    public enum SortDirection
    {
        Ascending,
        Descending
    }
}