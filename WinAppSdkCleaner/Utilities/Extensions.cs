namespace WinAppSdkCleaner.Utilities;

internal static class Extensions
{
    public static DependencyObject? FindChild(this DependencyObject parent, Type type, string? name = null)
    {
        Stack<DependencyObject> stack = new(16);
        stack.Push(parent);

        while (stack.Count > 0)
        {
            DependencyObject node = stack.Pop();
            int count = VisualTreeHelper.GetChildrenCount(node);

            for (int index = 0; index < count; index++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(node, index);

                if ((child.GetType() == type) &&
                    ((name is null) || ((child is FrameworkElement fe) && string.Equals(fe.Name, name))))
                {
                    return child;
                }

                stack.Push(child);
            }
        }

        return null;
    }

    extension(ListViewBase list)
    {
        public bool IsAnySelected => list.SelectionMode is not ListViewSelectionMode.None && 
                                     list.SelectedRanges.Any(range => range.Length > 0);

        public bool IsAllSelected => list.SelectionMode is not ListViewSelectionMode.None && 
                                     list.Items.Count > 0 &&
                                     list.SelectedRanges.Sum(range => range.Length) == list.Items.Count;
    }

    public static void DeselectAll(this ListViewBase list)
    {
        if (list.SelectionMode is not ListViewSelectionMode.None)
        {
            list.DeselectRange(new ItemIndexRange(0, (uint)list.Items.Count));
        }
    }
}
