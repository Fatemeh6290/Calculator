using Calculator.Models;

namespace Calculator.Services;

public class HistoryService
{
    private List<HistoryItem> _historyItems = new();
    public void SaveHistory(HistoryItem historyItem)
    {
        _historyItems.Add(historyItem);
    }

    public void ClearHistoryItem()
    {
        _historyItems.Clear();
        Console.WriteLine("History cleared");
    }

    public void ViewHistory()
    {
        if (_historyItems.Count == 0)
            Console.WriteLine("No history available");
        int index = 1;
        foreach (var item in _historyItems)
        {
            Console.WriteLine($"{index}.{item.Number1} {item.Operation} {item.Number2} = {item.Result}");
            index++;
        }
    }
}