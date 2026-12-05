public class Goal
{
    private string _name;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    public void SetPoints(int points)
    {
        _points = points;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public virtual int RecordEvent()
    {
        // Base goal behavior can be implemented by derived goal types.
        return 0;
    }

    public virtual bool IsComplete()
    {
        return false;
    }

    public virtual string GetDetailsString()
    {
        return $"{_name} ({_description})";
    }

    public virtual string GetSaveString()
    {
        return $"Goal:{_name}, {_description}, {_points}";
    }
}