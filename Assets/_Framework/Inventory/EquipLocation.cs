namespace Framework.Inventory
{
    /// <summary>
    /// Body/gear slots an <see cref="EquipableItem"/> can occupy. Lifted verbatim from
    /// RPG-master's GameDev.tv <c>EquipLocation</c> enum; the enum names (not their int values)
    /// are used as the persisted keys of <see cref="Equipment"/>'s save object.
    /// </summary>
    public enum EquipLocation
    {
        Helmet,
        Necklace,
        Body,
        Trousers,
        Boots,
        Weapon,
        Shield,
        Gloves,
    }
}
