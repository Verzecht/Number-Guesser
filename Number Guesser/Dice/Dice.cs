public class Dice : IDiceRoll
{
    private readonly Random _randomNumber; // Random instance for generating random numbers
    public List<DiceTypes> DiceTypes { get; } // stores the available dice types

    public Dice(Random randomNumber, List<DiceTypes> diceTypes) //receives Random and DiceType from constructor injection
    {
        _randomNumber = randomNumber;
        DiceTypes = diceTypes;
    }

    
    public int Roll(DiceTypes diceType) => _randomNumber.Next(1, diceType.DiceSides + 1); // Roll a specific die type

}
