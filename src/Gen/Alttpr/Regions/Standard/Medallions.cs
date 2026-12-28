// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class Medallions : Region
{
    public Medallions(World world) : base(world)
    {
        Name = "Special";
        Locations = new Places
        {
            new Location(Spot.Medallion, "Turtle Rock Medallion", this, null, 0x180023, 0x5020, 0x50FF, 0x51DE),
            new Location(Spot.Medallion, "Misery Mire Medallion", this, null, 0x180022, null, null, null, 0x4FF2, 0x50D1, 0x51B0),
        };
    }
}
