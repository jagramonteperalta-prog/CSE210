using System.IO.Compression;

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }

        return 0;
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public void SetComplete(bool isComplete)
    {
        _isComplete = isComplete;
    }
    public override string GetDetailsString()
    {
        string status = _isComplete ? "X" : " ";

        return $"[{status}] {GetName()} ({GetDescription()})";
    }

    public override string GetSaveString()
    {
        return $"SimpleGoal:{GetName()}, {GetDescription()}, {GetPoints()}, {_isComplete})";
    }
}