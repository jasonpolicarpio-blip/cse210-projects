public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string shortName, string description, int points, int target, int bonus) : base(shortName, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    public override void RecordEvent()
    {
        if (_amountCompleted < _target)
        {
            _amountCompleted++;

            Console.WriteLine($"Congratulations! You earned {GetPoints()} points!");

            if (_amountCompleted == _target)
            {
                Console.WriteLine($"You completed your goal! Bonus: {_bonus} points!");

            }

        }
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {GetShortName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal, {GetShortName()}, {GetDescription()}, {GetPoints()}, {_target}, {_bonus}, {_amountCompleted}";
    }

    public int GetBonus()
    {
        return _bonus;
    }
}