// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class Fountains : Region
{
    public Fountains(World world) : base(world)
    {
        Name = "Special";
        Locations = new Places
        {
            new Location(Spot.Fountain, "Waterfall Bottle", this, 0x348FF),
            new Location(Spot.Fountain, "Pyramid Bottle", this, 0x3493B),
        };
    }
}
