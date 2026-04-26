namespace Code.HN.Weapons.Upgrades
{
    public interface IModifier
    {
        string PropertyPath { get; }
        void Apply(Weapon weapon);
    }
}