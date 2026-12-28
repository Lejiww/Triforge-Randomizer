// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>What the pedestal, the tablets and the credits say of the item found there.</summary>
internal static class ItemWords
{
    public static string PedestalCredits(Item item)
    {
        switch (item.Id)
        {
            case Id.BigKeyA2:
                return "la key of evils bane";
        }
        switch (item.Kind)
        {
            case Kind.Key: case Kind.BigKey:
                return "and the key";
            case Kind.Map:
                return "and the map";
            case Kind.Compass:
                return "and the compass";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield:
                return "the plastic sword";
            case Id.L2Sword: case Id.MasterSword:
                return "and the master sword";
            case Id.L3Sword:
                return "the tempered sword";
            case Id.L4Sword:
                return "and the butter sword";
            case Id.BlueShield:
                return "the useless shield";
            case Id.RedShield:
                return "near useless shield";
            case Id.MirrorShield:
                return "and the ditto shield";
            case Id.FireRod:
                return "and the rage rod";
            case Id.IceRod:
                return "and the freeze ray";
            case Id.Hammer:
                return "and m c hammer";
            case Id.Hookshot:
                return "and the tickle beam";
            case Id.Bow: case Id.BowAndArrows: case Id.ProgressiveBow:
                return "the stick and twine";
            case Id.BowAndSilverArrows:
                return "the stick and shine";
            case Id.Boomerang:
                return "the backlash stick";
            case Id.RedBoomerang:
                return "and the rebound rod";
            case Id.Powder:
                return "and the magic sack";
            case Id.Bombos:
                return "and the swirly coin";
            case Id.Ether:
                return "and the bolt coin";
            case Id.Quake:
                return "and the wavy coin";
            case Id.Lamp:
                return "and the flashlight";
            case Id.Shovel:
                return "and the flute scoop";
            case Id.CaneOfSomaria:
                return "the walking stick";
            case Id.CaneOfByrna:
                return "and the blue bat";
            case Id.Cape:
                return "the camouflage cape";
            case Id.MagicMirror:
                return "the face reflector";
            case Id.PowerGlove:
                return "and the grey mittens";
            case Id.TitansMitt:
                return "and the golden glove";
            case Id.BookOfMudora:
                return "and the story book";
            case Id.Flippers:
                return "the water airfoil";
            case Id.MoonPearl:
                return "and the jaw breaker";
            case Id.BugCatchingNet:
                return "and the surprise net";
            case Id.BlueMail:
                return "and the banana hat";
            case Id.RedMail:
                return "and the eggplant hat";
            case Id.PieceOfHeart:
                return "and the broken heart";
            case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "and the full heart";
            case Id.Bomb:
                return "and the explosion";
            case Id.ThreeBombs:
                return "the explosions";
            case Id.TenBombs:
                return "the many explosions";
            case Id.Mushroom:
                return "and the legal potions";
            case Id.Bottle:
                return "and the terrarium";
            case Id.BottleWithRedPotion:
                return "and the red goo";
            case Id.BottleWithGreenPotion:
                return "and the green goo";
            case Id.BottleWithBluePotion:
                return "and the blue goo";
            case Id.BottleWithGoldBee:
                return "and the beetor";
            case Id.BottleWithBee:
                return "and the mad friend";
            case Id.BottleWithFairy:
                return "and the fairy friend";
            case Id.Heart:
                return "and the tiny heart";
            case Id.Arrow:
                return "the vampire skewer";
            case Id.TenArrows:
                return "the vampire skewers";
            case Id.SmallMagic:
                return "and the tiny pouch";
            case Id.OneRupee: case Id.FiveRupees:
                return "the pocket change";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "and the couch cash";
            case Id.OneHundredRupees:
                return "and the rupee stash";
            case Id.ThreeHundredRupees:
                return "and the rupee hoard";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "and the duck call";
            case Id.PegasusBoots:
                return "and the sprint shoes";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "and the bomb booster";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "and the arrow boost";
            case Id.SilverArrowUpgrade:
                return "and the razer blade";
            case Id.HalfMagic: case Id.QuarterMagic:
                return "and the magic saver";
            case Id.Rupoor:
                return "and the toll-booth";
            case Id.RedClock:
                return "and the ruby clock";
            case Id.BlueClock:
                return "the sapphire clock";
            case Id.GreenClock:
                return "the emerald clock";
            case Id.ProgressiveSword:
                return "the unknown sword";
            case Id.ProgressiveShield:
                return "the unknown shield";
            case Id.ProgressiveArmor:
                return "the unknown hat";
            case Id.ProgressiveGlove:
                return "the magic hand cover";
            case Id.singleRNG: case Id.multiRNG:
                return "the whatever";
            case Id.Triforce:
                return "and the triforce";
            case Id.PowerStar:
                return "and the power star";
            case Id.TriforcePiece:
                return "the triforce piece";
            case Id.Nothing: default:
                return "and nothing";
        }
    }

    public static string Pedestal(Item item)
    {
        switch (item.Id)
        {
            case Id.BigKeyA2:
                return "The Big Key\nof evil's bane";
            case Id.BigKeyD7:
                return "The big key\nof terrapins";
            case Id.BigKeyD4:
                return "The Big Key\nof rogues";
            case Id.BigKeyP3:
                return "The big key\nto moldorm's\nheart";
            case Id.BigKeyD5:
                return "A frozen\nbig key\nrests here";
            case Id.BigKeyD3:
                return "The big key\nof the dark\nforest";
            case Id.BigKeyD6:
                return "The big key\nto Vitreous";
            case Id.BigKeyD1:
                return "Hammeryump\nwith this\nbig key";
            case Id.BigKeyD2:
                return "The Big key\nto the swamp";
            case Id.BigKeyA1:
                return "Okay, this big\nkey doesn't\nreally exist";
            case Id.BigKeyP2:
                return "Sand spills\nout of this\nbig key";
            case Id.BigKeyP1:
                return "The big key\nof the east";
            case Id.BigKeyH1: case Id.BigKeyH2:
                return "You should\nhave got this\nfrom a guard";
            case Id.KeyA2:
                return "The small key\nof evil's bane";
            case Id.KeyD7:
                return "The small key\nof terrapins";
            case Id.KeyD4:
                return "The small key\nof rogues";
            case Id.KeyP3:
                return "The key\nto moldorm's\nbasement";
            case Id.KeyD5:
                return "A frozen\nsmall key\nrests here";
            case Id.KeyD3:
                return "The small key\nof the dark\nforest";
            case Id.KeyD6:
                return "The small key\nto Vitreous";
            case Id.KeyD1:
                return "A small key\nthat steals\nlight";
            case Id.KeyD2:
                return "Access to\nthe swamp\nis granted";
            case Id.KeyA1:
                return "Agahnim\nhalfway\nunlocked";
            case Id.KeyP2:
                return "Sand spills\nout of this\nsmall key";
            case Id.KeyP1:
                return "Okay, this\nkey doesn't\nreally exist";
            case Id.KeyH1: case Id.KeyH2:
                return "The key to\nthe castle";
        }
        switch (item.Kind)
        {
            case Kind.Key:
                return "A small key\nto the Kingdom";
            case Kind.BigKey:
                return "A big key\nto the Kingdom";
            case Kind.Map:
                return "You can now\nfind your way\nhome!";
            case Kind.Compass:
                return "Now you know\nwhere the boss\nhides!";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield:
                return "A pathetic\nsword rests\nhere!";
            case Id.L2Sword: case Id.MasterSword:
                return "I thought this\nwas meant to\nbe randomized?";
            case Id.L3Sword:
                return "I stole the\nblacksmith's\njob!";
            case Id.L4Sword:
                return "The butter\nsword rests\nhere!";
            case Id.BlueShield:
                return "Now you can\ndefend against\npebbles!";
            case Id.RedShield:
                return "Now you can\ndefend against\nfireballs!";
            case Id.MirrorShield:
                return "Now you can\ndefend against\nlasers!";
            case Id.FireRod:
                return "I'm the hot\nrod. I make\nthings burn!";
            case Id.IceRod:
                return "I'm the cold\nrod. I make\nthings freeze!";
            case Id.Hammer:
                return "stop\nhammer time!";
            case Id.Hookshot:
                return "BOING!!!\nBOING!!!\nBOING!!!";
            case Id.Bow: case Id.ProgressiveBow:
                return "You have\nchosen the\narcher class.";
            case Id.BowAndArrows:
                return "You are now an\naverage archer";
            case Id.BowAndSilverArrows:
                return "You are now a\nmaster archer!";
            case Id.Boomerang:
                return "No matter what\nyou do, blue\nreturns to you";
            case Id.RedBoomerang:
                return "No matter what\nyou do, red\nreturns to you";
            case Id.Powder:
                return "you can turn\nanti-faeries\ninto faeries";
            case Id.Bombos:
                return "Burn, baby,\nburn! Fear my\nring of fire!";
            case Id.Ether:
                return "This magic\ncoin freezes\neverything!";
            case Id.Quake:
                return "Maxing out the\nRichter scale\nis what I do!";
            case Id.Lamp:
                return "Baby, baby,\nbaby.\nLight my way!";
            case Id.Shovel:
                return "Can\n   You\n      Dig it?";
            case Id.CaneOfSomaria:
                return "I make blocks\nto hold down\nswitches!";
            case Id.CaneOfByrna:
                return "Use this to\nbecome\ninvincible!";
            case Id.Cape:
                return "Wear this to\nbecome\ninvisible!";
            case Id.MagicMirror:
                return "Isn't your\nreflection so\npretty?";
            case Id.PowerGlove:
                return "Now you can\nlift weak\nstuff!";
            case Id.TitansMitt:
                return "Now you can\nlift heavy\nstuff!";
            case Id.BookOfMudora:
                return "This is a\nparadox?!";
            case Id.Flippers:
                return "fancy a swim?";
            case Id.MoonPearl:
                return "  Bunny Link\n      be\n     gone!";
            case Id.BugCatchingNet:
                return "Let's catch\nsome bees and\nfaeries!";
            case Id.BlueMail:
                return "Now you're a\nblue elf!";
            case Id.RedMail:
                return "Now you're a\nred elf!";
            case Id.PieceOfHeart:
                return "Just a little\npiece of love!";
            case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "Maximum health\nincreased!\nYeah!";
            case Id.Bomb:
                return "I make things\ngo BOOM! But\njust once.";
            case Id.ThreeBombs:
                return "I make things\ngo triple\nBOOM!!!";
            case Id.TenBombs:
                return "I make things\ngo BOOM!\nso many times!";
            case Id.Mushroom:
                return "I'm a fun guy!\n\nI'm a funghi!";
            case Id.Bottle:
                return "Now you can\nstore potions\nand stuff!";
            case Id.BottleWithRedPotion:
                return "You see red\ngoo in a\nbottle?";
            case Id.BottleWithGreenPotion:
                return "You see green\ngoo in a\nbottle?";
            case Id.BottleWithBluePotion:
                return "You see blue\ngoo in a\nbottle?";
            case Id.BottleWithGoldBee: case Id.BottleWithBee:
                return "Release me\nso I can go\nbzzzzz!";
            case Id.BottleWithFairy:
                return "If you die\nI will revive\nyou!";
            case Id.Heart:
                return "I'm a lonely\nheart.";
            case Id.Arrow:
                return "a lonely arrow\nsits here.";
            case Id.TenArrows:
                return "This will give\nyou ten shots\nwith your bow!";
            case Id.SmallMagic:
                return "A tiny magic\nrefill rests\nhere";
            case Id.OneRupee: case Id.FiveRupees:
                return "Just pocket\nchange. Move\nright along.";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "Just couch\ncash. Move\nright along.";
            case Id.OneHundredRupees:
                return "A rupee stash!\nOh yeah!";
            case Id.ThreeHundredRupees:
                return "A rupee hoard!\nOh yeah!";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "Save the duck\nand fly to\nfreedom!";
            case Id.PegasusBoots:
                return "Gotta go fast!";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "increase bomb\nstorage, low\nlow price";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "increase arrow\nstorage, low\nlow price";
            case Id.SilverArrowUpgrade:
                return "Do you fancy\nsilver tipped\narrows?";
            case Id.HalfMagic:
                return "Your magic\npower has been\ndoubled!";
            case Id.QuarterMagic:
                return "Your magic\npower has been\nquadrupled!";
            case Id.PendantOfCourage:
                return "Courage for\nthose who\nalready had it";
            case Id.PendantOfWisdom:
                return "Wisdom for\nthose who\nalready had it";
            case Id.PendantOfPower:
                return "Power for\nthose who\nalready had it";
            case Id.Rupoor:
                return "This is not\nreally worth\nyour time";
            case Id.RedClock:
                return "like the sands\nthrough a red\nhourglass";
            case Id.BlueClock:
                return "sapphire sand\ntrickles down";
            case Id.GreenClock:
                return "tick tock\ntick tock";
            case Id.ProgressiveSword:
                return "a better copy\nof your sword\nfor your time";
            case Id.ProgressiveShield:
                return "have a better\ndefense in\nfront of you";
            case Id.ProgressiveArmor:
                return "time for a\nchange of\nclothes?";
            case Id.ProgressiveGlove:
                return "a way to lift\nheavier things";
            case Id.singleRNG: case Id.multiRNG:
                return "who knows? you\nprobably don't\nneed this.";
            case Id.Triforce:
                return "\n   YOU WIN!";
            case Id.PowerStar:
                return "Aim for the\nmoon. You may\nhit a 'star'";
            case Id.TriforcePiece:
                return "a yellow\ntriangle\nyou need this";
            case Id.Nothing: default:
                return "Don't waste\nyour time!";
        }
    }

    public static string GroveCredits(Item item)
    {
        switch (item.Kind)
        {
            case Kind.Key: case Kind.BigKey:
                return "key boy picks locks again";
            case Kind.Map:
                return "map boy navigates again";
            case Kind.Compass:
                return "compass boy finds boss again";
        }
        switch (item.Id)
        {
            case Id.ProgressiveSword: case Id.L1Sword: case Id.L1SwordAndShield: case Id.L2Sword: case Id.MasterSword: case Id.L3Sword: case Id.L4Sword:
                return "sword boy fights again";
            case Id.ProgressiveShield: case Id.BlueShield: case Id.RedShield: case Id.MirrorShield:
                return "shield boy defends again";
            case Id.FireRod:
                return "firestarter boy burns again";
            case Id.IceRod:
                return "ice-cube boy freezes again";
            case Id.Hammer:
                return "stop, hammer time";
            case Id.Hookshot:
                return "beam boy tickles again";
            case Id.Bow: case Id.BowAndArrows: case Id.BowAndSilverArrows: case Id.ProgressiveBow:
                return "archer boy shoots again";
            case Id.Boomerang:
                return "throwing boy plays fetch again";
            case Id.RedBoomerang:
                return "magical boy plays fetch again";
            case Id.Powder:
                return "magic boy plays marbles again";
            case Id.Bombos:
                return "medallion boy melts room again";
            case Id.Ether:
                return "medallion boy sees floor again";
            case Id.Quake:
                return "medallion boy shakes dirt again";
            case Id.Lamp:
                return "illuminated boy can see again";
            case Id.Shovel:
                return "shovel boy digs again";
            case Id.CaneOfSomaria:
                return "cane boy makes blocks again";
            case Id.CaneOfByrna:
                return "cane boy encircles again";
            case Id.Cape:
                return "dapper boy hides again";
            case Id.MagicMirror:
                return "narcissistic boy is happy again";
            case Id.ProgressiveGlove: case Id.PowerGlove:
                return "body-building boy lifts again";
            case Id.TitansMitt:
                return "body-building boy has gold again";
            case Id.BookOfMudora:
                return "book-worm boy can read again";
            case Id.Flippers:
                return "swimming boy swims again";
            case Id.MoonPearl:
                return "moon boy plays ball again";
            case Id.BugCatchingNet:
                return "wrong boy catches bees again";
            case Id.BlueMail:
                return "tailor boy banana hatted again";
            case Id.RedMail:
                return "tailor boy fears nothing again";
            case Id.PieceOfHeart:
                return "life boy feels some love again";
            case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "life boy feels love again";
            case Id.Bomb:
                return "'splosion boy explodes again";
            case Id.ThreeBombs:
                return "'splosion boy explodes again";
            case Id.TenBombs:
                return "'splosion boy explodes again";
            case Id.Mushroom:
                return "shroom boy sells potions again";
            case Id.Bottle:
                return "bottle boy has terrarium again";
            case Id.BottleWithRedPotion:
                return "bottle boy has red goo again";
            case Id.BottleWithGreenPotion:
                return "bottle boy has green goo again";
            case Id.BottleWithBluePotion:
                return "bottle boy has blue goo again";
            case Id.BottleWithGoldBee:
                return "bottle boy has beetor again";
            case Id.BottleWithBee:
                return "bottle boy has mad bee again";
            case Id.BottleWithFairy:
                return "bottle boy has friend again";
            case Id.Heart:
                return "loving boy has affection again";
            case Id.Arrow:
                return "archer boy sews again";
            case Id.TenArrows:
                return "archer boy sews again";
            case Id.SmallMagic:
                return "magic boy summons again";
            case Id.OneRupee: case Id.FiveRupees: case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "destitute boy has lunch again";
            case Id.OneHundredRupees:
                return "affluent boy goes shopping again";
            case Id.ThreeHundredRupees:
                return "fat-cat boy is rich again";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "ocarina boy plays again";
            case Id.PegasusBoots:
                return "gotta-go-fast boy runs again";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "upgrade boy explodes more again";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "upgrade boy sews more again";
            case Id.SilverArrowUpgrade:
                return "archer boy shines again";
            case Id.HalfMagic: case Id.QuarterMagic:
                return "magic boy saves magic again";
            case Id.Rupoor:
                return "affluent boy steals rupees";
            case Id.RedClock:
                return "moment boy travels time again";
            case Id.BlueClock:
                return "moment boy time travels again";
            case Id.GreenClock:
                return "moment boy adjusts time again";
            case Id.ProgressiveArmor:
                return "tailor boy has threads again";
            case Id.singleRNG: case Id.multiRNG:
                return "unknown boy somethings again";
            case Id.Triforce:
                return "greedy boy wins game again";
            case Id.PowerStar:
                return "mario powers up again";
            case Id.TriforcePiece:
                return "wise boy has triangle again";
            case Id.Nothing: default:
                return "empty boy does nothing again";
        }
    }

    public static string BombosTablet(Item item)
    {
        switch (item.Id)
        {
            case Id.BigKeyA2:
                return "The big key\nof evil's bane";
            case Id.BigKeyD7:
                return "The big key\nof terrapins";
            case Id.BigKeyD4:
                return "The big key\nof rogues";
            case Id.BigKeyP3:
                return "The big key\nto moldorm's\nheart";
            case Id.BigKeyD5:
                return "A frozen\nbig key\nrests here";
            case Id.BigKeyD3:
                return "The big key\nof the dark\nforest";
            case Id.BigKeyD6:
                return "The big key\nto Vitreous";
            case Id.BigKeyD1:
                return "Hammeryump\nwith this\nbig key";
            case Id.BigKeyD2:
                return "The big key\nto the swamp";
            case Id.BigKeyA1:
                return "Okay, this big\nkey doesn't\nreally exist";
            case Id.BigKeyP2:
                return "Sand spills\nout of this\nbig key";
            case Id.BigKeyP1:
                return "The big key\nof the east";
            case Id.BigKeyH1: case Id.BigKeyH2:
                return "You should\nhave got this\nfrom a guard";
            case Id.KeyA2:
                return "The small key\nof evil's bane";
            case Id.KeyD7:
                return "The small key\nof terrapins";
            case Id.KeyD4:
                return "The small key\nof rogues";
            case Id.KeyP3:
                return "The key\nto moldorm's\nbasement";
            case Id.KeyD5:
                return "A frozen\nsmall key\nrests here";
            case Id.KeyD3:
                return "The small key\nof the dark\nforest";
            case Id.KeyD6:
                return "The small key\nto Vitreous";
            case Id.KeyD1:
                return "A small key\nthat steals\nlight";
            case Id.KeyD2:
                return "Access to\nthe swamp\nis granted";
            case Id.KeyA1:
                return "Agahnim\nhalfway\nunlocked";
            case Id.KeyP2:
                return "Sand spills\nout of this\nsmall key";
            case Id.KeyP1:
                return "Okay, this\nkey doesn't\nreally exist";
            case Id.KeyH1: case Id.KeyH2:
                return "The key to\nthe castle";
        }
        switch (item.Kind)
        {
            case Kind.Key:
                return "A small key\nto the Kingdom";
            case Kind.BigKey:
                return "A big key\nto the Kingdom";
            case Kind.Map:
                return "You can now\nfind your way\nhome!";
            case Kind.Compass:
                return "Now you know\nwhere the boss\nhides!";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield:
                return "A pathetic\nsword rests\nhere!";
            case Id.L2Sword: case Id.MasterSword:
                return "Look at me!\nI am the\npedestal!";
            case Id.L3Sword:
                return "I stole the\nblacksmith's\njob!";
            case Id.L4Sword:
                return "The butter\nsword rests\nhere!";
            case Id.BlueShield:
                return "Now you can\ndefend against\npebbles!";
            case Id.RedShield:
                return "Now you can\ndefend against\nfireballs!";
            case Id.MirrorShield:
                return "Now you can\ndefend against\nlasers!";
            case Id.FireRod:
                return "I'm the hot\nrod. I make\nthings burn!";
            case Id.IceRod:
                return "I'm the cold\nrod. I make\nthings freeze!";
            case Id.Hammer:
                return "stop\nhammer time!";
            case Id.Hookshot:
                return "BOING!!!\nBOING!!!\nBOING!!!";
            case Id.Bow: case Id.ProgressiveBow:
                return "You have\nchosen the\narcher class.";
            case Id.BowAndArrows:
                return "You are now an\naverage archer";
            case Id.BowAndSilverArrows:
                return "You are now a\nmaster archer!";
            case Id.Boomerang:
                return "No matter what\nyou do, blue\nreturns to you";
            case Id.RedBoomerang:
                return "No matter what\nyou do, red\nreturns to you";
            case Id.Powder:
                return "you can turn\nanti-faeries\ninto faeries";
            case Id.Bombos:
                return "Burn, baby,\nburn! Fear my\nring of fire!";
            case Id.Ether:
                return "This magic\ncoin freezes\neverything!";
            case Id.Quake:
                return "Maxing out the\nRichter scale\nis what I do!";
            case Id.Lamp:
                return "Baby, baby,\nbaby.\nLight my way!";
            case Id.Shovel:
                return "Can\n   You\n      Dig it?";
            case Id.CaneOfSomaria:
                return "I make blocks\nto hold down\nswitches!";
            case Id.CaneOfByrna:
                return "Use this to\nbecome\ninvincible!";
            case Id.Cape:
                return "Wear this to\nbecome\ninvisible!";
            case Id.MagicMirror:
                return "Isn't your\nreflection so\npretty?";
            case Id.PowerGlove:
                return "Now you can\nlift weak\nstuff!";
            case Id.TitansMitt:
                return "Now you can\nlift heavy\nstuff!";
            case Id.BookOfMudora:
                return "This is a\nparadox?!";
            case Id.Flippers:
                return "fancy a swim?";
            case Id.MoonPearl:
                return "  Bunny Link\n      be\n     gone!";
            case Id.BugCatchingNet:
                return "Let's catch\nsome bees and\nfaeries!";
            case Id.BlueMail:
                return "Now you're a\nblue elf!";
            case Id.RedMail:
                return "Now you're a\nred elf!";
            case Id.PieceOfHeart:
                return "Just a little\npiece of love!";
            case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "Maximum health\nincreased!\nYeah!";
            case Id.Bomb:
                return "I make things\ngo BOOM! But\njust once.";
            case Id.ThreeBombs:
                return "I make things\ngo triple\nBOOM!!!";
            case Id.TenBombs:
                return "I make things\ngo BOOM!\nso many times!";
            case Id.Mushroom:
                return "I'm a fun guy!\n\nI'm a funghi!";
            case Id.Bottle:
                return "Now you can\nstore potions\nand stuff!";
            case Id.BottleWithRedPotion:
                return "You see red\ngoo in a\nbottle?";
            case Id.BottleWithGreenPotion:
                return "You see green\ngoo in a\nbottle?";
            case Id.BottleWithBluePotion:
                return "You see blue\ngoo in a\nbottle?";
            case Id.BottleWithGoldBee: case Id.BottleWithBee:
                return "Release me\nso I can go\nbzzzzz!";
            case Id.BottleWithFairy:
                return "If you die\nI will revive\nyou!";
            case Id.Heart:
                return "I'm a lonely\nheart.";
            case Id.Arrow:
                return "a lonely arrow\nsits here.";
            case Id.TenArrows:
                return "This will give\nyou ten shots\nwith your bow!";
            case Id.SmallMagic:
                return "A tiny magic\nrefill rests\nhere";
            case Id.OneRupee: case Id.FiveRupees:
                return "Just pocket\nchange. Move\nright along.";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "Just couch\ncash. Move\nright along.";
            case Id.OneHundredRupees:
                return "A rupee stash!\nOh yeah!";
            case Id.ThreeHundredRupees:
                return "A rupee hoard!\nOh yeah!";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "Save the duck\nand fly to\nfreedom!";
            case Id.PegasusBoots:
                return "Gotta go fast!";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "increase bomb\nstorage, low\nlow price";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "increase arrow\nstorage, low\nlow price";
            case Id.SilverArrowUpgrade:
                return "Do you fancy\nsilver tipped\narrows?";
            case Id.HalfMagic:
                return "Your magic\npower has been\ndoubled!";
            case Id.QuarterMagic:
                return "Your magic\npower has been\nquadrupled!";
            case Id.PendantOfCourage:
                return "Courage for\nthose who\nalready had it";
            case Id.PendantOfWisdom:
                return "Wisdom for\nthose who\nalready had it";
            case Id.PendantOfPower:
                return "Power for\nthose who\nalready had it";
            case Id.Rupoor:
                return "This is not\nreally worth\nyour time";
            case Id.RedClock:
                return "like the sands\nthrough a red\nhourglass";
            case Id.BlueClock:
                return "sapphire sand\ntrickles down";
            case Id.GreenClock:
                return "tick tock\ntick tock";
            case Id.ProgressiveSword:
                return "a better copy\nof your sword\nfor your time";
            case Id.ProgressiveShield:
                return "have a better\ndefense in\nfront of you";
            case Id.ProgressiveArmor:
                return "time for a\nchange of\nclothes?";
            case Id.ProgressiveGlove:
                return "a way to lift\nheavier things";
            case Id.singleRNG: case Id.multiRNG:
                return "who knows? you\nprobably don't\nneed this.";
            case Id.Triforce:
                return "\n   YOU WIN!";
            case Id.PowerStar:
                return "Aim for the\nmoon. You may\nhit a 'star'";
            case Id.TriforcePiece:
                return "a yellow\ntriangle\nyou need this";
            case Id.Nothing: default:
                return "Don't waste\nyour time!";
        }
    }

    public static string EtherTablet(Item item)
    {
        switch (item.Id)
        {
            case Id.BigKeyA2:
                return "The big key\nof evil's bane";
            case Id.BigKeyD7:
                return "The big key\nof terrapins";
            case Id.BigKeyD4:
                return "The big key\nof rogues";
            case Id.BigKeyP3:
                return "The big key\nto moldorm's\nheart";
            case Id.BigKeyD5:
                return "A frozen\nbig key\nrests here";
            case Id.BigKeyD3:
                return "The big key\nof the dark\nforest";
            case Id.BigKeyD6:
                return "The big key\nto Vitreous";
            case Id.BigKeyD1:
                return "Hammeryump\nwith this\nbig key";
            case Id.BigKeyD2:
                return "The big key\nto the swamp";
            case Id.BigKeyA1:
                return "Okay, this big\nkey doesn't\nreally exist";
            case Id.BigKeyP2:
                return "Sand spills\nout of this\nbig key";
            case Id.BigKeyP1:
                return "The big key\nof the east";
            case Id.BigKeyH1: case Id.BigKeyH2:
                return "You should\nhave got this\nfrom a guard";
            case Id.KeyA2:
                return "The small key\nof evil's bane";
            case Id.KeyD7:
                return "The small key\nof terrapins";
            case Id.KeyD4:
                return "The small key\nof rogues";
            case Id.KeyP3:
                return "The key\nto moldorm's\nbasement";
            case Id.KeyD5:
                return "A frozen\nsmall key\nrests here";
            case Id.KeyD3:
                return "The small key\nof the dark\nforest";
            case Id.KeyD6:
                return "The small key\nto Vitreous";
            case Id.KeyD1:
                return "A small key\nthat steals\nlight";
            case Id.KeyD2:
                return "Access to\nthe swamp\nis granted";
            case Id.KeyA1:
                return "Agahnim\nhalfway\nunlocked";
            case Id.KeyP2:
                return "Sand spills\nout of this\nsmall key";
            case Id.KeyP1:
                return "Okay, this\nkey doesn't\nreally exist";
            case Id.KeyH1: case Id.KeyH2:
                return "The key to\nthe castle";
        }
        switch (item.Kind)
        {
            case Kind.Key:
                return "A small key\nto the Kingdom";
            case Kind.BigKey:
                return "A big key\nto the Kingdom";
            case Kind.Map:
                return "You can now\nfind your way\nhome!";
            case Kind.Compass:
                return "Now you know\nwhere the boss\nhides!";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield:
                return "A pathetic\nsword rests\nhere!";
            case Id.L2Sword: case Id.MasterSword:
                return "Look at me!\nI am the\npedestal!";
            case Id.L3Sword:
                return "I stole the\nblacksmith's\njob!";
            case Id.L4Sword:
                return "The butter\nsword rests\nhere!";
            case Id.BlueShield:
                return "Now you can\ndefend against\npebbles!";
            case Id.RedShield:
                return "Now you can\ndefend against\nfireballs!";
            case Id.MirrorShield:
                return "Now you can\ndefend against\nlasers!";
            case Id.FireRod:
                return "I'm the hot\nrod. I make\nthings burn!";
            case Id.IceRod:
                return "I'm the cold\nrod. I make\nthings freeze!";
            case Id.Hammer:
                return "stop\nhammer time!";
            case Id.Hookshot:
                return "BOING!!!\nBOING!!!\nBOING!!!";
            case Id.Bow: case Id.ProgressiveBow:
                return "You have\nchosen the\narcher class.";
            case Id.BowAndArrows:
                return "You are now an\naverage archer";
            case Id.BowAndSilverArrows:
                return "You are now a\nmaster archer!";
            case Id.Boomerang:
                return "No matter what\nyou do, blue\nreturns to you";
            case Id.RedBoomerang:
                return "No matter what\nyou do, red\nreturns to you";
            case Id.Powder:
                return "you can turn\nanti-faeries\ninto faeries";
            case Id.Bombos:
                return "Burn, baby,\nburn! Fear my\nring of fire!";
            case Id.Ether:
                return "This magic\ncoin freezes\neverything!";
            case Id.Quake:
                return "Maxing out the\nRichter scale\nis what I do!";
            case Id.Lamp:
                return "Baby, baby,\nbaby.\nLight my way!";
            case Id.Shovel:
                return "Can\n   You\n      Dig it?";
            case Id.CaneOfSomaria:
                return "I make blocks\nto hold down\nswitches!";
            case Id.CaneOfByrna:
                return "Use this to\nbecome\ninvincible!";
            case Id.Cape:
                return "Wear this to\nbecome\ninvisible!";
            case Id.MagicMirror:
                return "Isn't your\nreflection so\npretty?";
            case Id.PowerGlove:
                return "Now you can\nlift weak\nstuff!";
            case Id.TitansMitt:
                return "Now you can\nlift heavy\nstuff!";
            case Id.BookOfMudora:
                return "This is a\nparadox?!";
            case Id.Flippers:
                return "fancy a swim?";
            case Id.MoonPearl:
                return "  Bunny Link\n      be\n     gone!";
            case Id.BugCatchingNet:
                return "Let's catch\nsome bees and\nfaeries!";
            case Id.BlueMail:
                return "Now you're a\nblue elf!";
            case Id.RedMail:
                return "Now you're a\nred elf!";
            case Id.PieceOfHeart:
                return "Just a little\npiece of love!";
            case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "Maximum health\nincreased!\nYeah!";
            case Id.Bomb:
                return "I make things\ngo BOOM! But\njust once.";
            case Id.ThreeBombs:
                return "I make things\ngo triple\nBOOM!!!";
            case Id.TenBombs:
                return "I make things\ngo BOOM!\nso many times!";
            case Id.Mushroom:
                return "I'm a fun guy!\n\nI'm a funghi!";
            case Id.Bottle:
                return "Now you can\nstore potions\nand stuff!";
            case Id.BottleWithRedPotion:
                return "You see red\ngoo in a\nbottle?";
            case Id.BottleWithGreenPotion:
                return "You see green\ngoo in a\nbottle?";
            case Id.BottleWithBluePotion:
                return "You see blue\ngoo in a\nbottle?";
            case Id.BottleWithGoldBee: case Id.BottleWithBee:
                return "Release me\nso I can go\nbzzzzz!";
            case Id.BottleWithFairy:
                return "If you die\nI will revive\nyou!";
            case Id.Heart:
                return "I'm a lonely\nheart.";
            case Id.Arrow:
                return "a lonely arrow\nsits here.";
            case Id.TenArrows:
                return "This will give\nyou ten shots\nwith your bow!";
            case Id.SmallMagic:
                return "A tiny magic\nrefill rests\nhere";
            case Id.OneRupee: case Id.FiveRupees:
                return "Just pocket\nchange. Move\nright along.";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "Just couch\ncash. Move\nright along.";
            case Id.OneHundredRupees:
                return "A rupee stash!\nOh yeah!";
            case Id.ThreeHundredRupees:
                return "A rupee hoard!\nOh yeah!";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "Save the duck\nand fly to\nfreedom!";
            case Id.PegasusBoots:
                return "Gotta go fast!";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "increase bomb\nstorage, low\nlow price";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "increase arrow\nstorage, low\nlow price";
            case Id.SilverArrowUpgrade:
                return "Do you fancy\nsilver tipped\narrows?";
            case Id.HalfMagic:
                return "Your magic\npower has been\ndoubled!";
            case Id.QuarterMagic:
                return "Your magic\npower has been\nquadrupled!";
            case Id.PendantOfCourage:
                return "Courage for\nthose who\nalready had it";
            case Id.PendantOfWisdom:
                return "Wisdom for\nthose who\nalready had it";
            case Id.PendantOfPower:
                return "Power for\nthose who\nalready had it";
            case Id.Rupoor:
                return "This is not\nreally worth\nyour time";
            case Id.RedClock:
                return "like the sands\nthrough a red\nhourglass";
            case Id.BlueClock:
                return "sapphire sand\ntrickles down";
            case Id.GreenClock:
                return "tick tock\ntick tock";
            case Id.ProgressiveSword:
                return "a better copy\nof your sword\nfor your time";
            case Id.ProgressiveShield:
                return "have a better\ndefense in\nfront of you";
            case Id.ProgressiveArmor:
                return "time for a\nchange of\nclothes?";
            case Id.ProgressiveGlove:
                return "a way to lift\nheavier things";
            case Id.singleRNG: case Id.multiRNG:
                return "who knows? you\nprobably don't\nneed this.";
            case Id.Triforce:
                return "\n   YOU WIN!";
            case Id.PowerStar:
                return "Aim for the\nmoon. You may\nhit a 'star'";
            case Id.TriforcePiece:
                return "a yellow\ntriangle\nyou need this";
            case Id.Nothing: default:
                return "Don't waste\nyour time!";
        }
    }

    public static string KidCredits(Item item)
    {
        switch (item.Kind)
        {
            case Kind.Key: case Kind.BigKey:
                return "the key-holding kid";
            case Kind.Map:
                return "the cartographer kid";
            case Kind.Compass:
                return "the navigating kid";
        }
        switch (item.Id)
        {
            case Id.ProgressiveSword: case Id.L1Sword: case Id.L1SwordAndShield: case Id.L2Sword: case Id.MasterSword: case Id.L3Sword: case Id.L4Sword:
                return "sword-wielding kid";
            case Id.ProgressiveShield: case Id.BlueShield: case Id.RedShield: case Id.MirrorShield:
                return "shield-wielding kid";
            case Id.FireRod:
                return "fire-starting kid";
            case Id.IceRod:
                return "the ice-bending kid";
            case Id.Hammer:
                return "hammer-smashing kid";
            case Id.Hookshot:
                return "tickle-monster kid";
            case Id.Bow: case Id.BowAndArrows: case Id.BowAndSilverArrows: case Id.ProgressiveBow:
                return "arrow-slinging kid";
            case Id.Boomerang:
                return "the bat-throwing kid";
            case Id.RedBoomerang:
                return "the bat-throwing kid";
            case Id.Powder:
                return "the sack-holding kid";
            case Id.Bombos:
                return "coin-collecting kid";
            case Id.Ether:
                return "coin-collecting kid";
            case Id.Quake:
                return "coin-collecting kid";
            case Id.Lamp:
                return "light-shining kid";
            case Id.Shovel:
                return "archaeologist kid";
            case Id.CaneOfSomaria:
                return "the block-making kid";
            case Id.CaneOfByrna:
                return "the spark-making kid";
            case Id.Cape:
                return "red riding-hood kid";
            case Id.MagicMirror:
                return "the narcissistic kid";
            case Id.ProgressiveGlove: case Id.PowerGlove: case Id.TitansMitt:
                return "body-building kid";
            case Id.BookOfMudora:
                return "the scholarly kid";
            case Id.Flippers:
                return "the swimming kid";
            case Id.MoonPearl:
                return "fortune-telling kid";
            case Id.BugCatchingNet:
                return "the bug-catching kid";
            case Id.ProgressiveArmor: case Id.BlueMail:
                return "the protected kid";
            case Id.RedMail:
                return "well-protected kid";
            case Id.PieceOfHeart: case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "the life-giving kid";
            case Id.Bomb: case Id.ThreeBombs: case Id.TenBombs:
                return "the bomb-holding kid";
            case Id.Mushroom:
                return "the potion-selling kid";
            case Id.Bottle:
                return "the terrarium kid";
            case Id.BottleWithRedPotion: case Id.BottleWithGreenPotion: case Id.BottleWithBluePotion:
                return "potion-slinging kid";
            case Id.BottleWithGoldBee: case Id.BottleWithBee:
                return "the bug-caught kid";
            case Id.BottleWithFairy:
                return "fairy-catching kid";
            case Id.Heart:
                return "affection-giving kid";
            case Id.Arrow: case Id.TenArrows:
                return "stick-collecting kid";
            case Id.SmallMagic:
                return "magic-slinging kid";
            case Id.OneRupee: case Id.FiveRupees:
                return "poverty-struck kid";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "the piggy-bank kid";
            case Id.OneHundredRupees:
                return "the kind-of-rich kid";
            case Id.ThreeHundredRupees:
                return "the really-rich kid";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "the duck-call kid";
            case Id.PegasusBoots:
                return "the running-man kid";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "boom-enlarging kid";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "quiver-enlarging kid";
            case Id.SilverArrowUpgrade:
                return "arrow-sharpening kid";
            case Id.HalfMagic: case Id.QuarterMagic:
                return "the magic-saving kid";
            case Id.Rupoor:
                return "the toll-booth kid";
            case Id.RedClock:
                return "the ruby-time kid";
            case Id.BlueClock:
                return "the indigo-time kid";
            case Id.GreenClock:
                return "the emerald-time kid";
            case Id.singleRNG: case Id.multiRNG:
                return "the something kid";
            case Id.Triforce:
                return "the game-winning kid";
            case Id.PowerStar:
                return "the starry-eyed kid";
            case Id.TriforcePiece:
                return "triforce-holding kid";
            case Id.Nothing: default:
                return "nothing-having kid";
        }
    }

    public static string UncleCredits(Item item)
    {
        switch (item.Kind)
        {
            case Kind.Key: case Kind.BigKey:
                return "your uncle picks locks";
            case Kind.Map:
                return "your uncle finds treasure";
            case Kind.Compass:
                return "your uncle navigates";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield: case Id.L2Sword: case Id.MasterSword: case Id.L3Sword: case Id.L4Sword: case Id.ProgressiveSword:
                return "your uncle recovers";
            case Id.BlueShield: case Id.RedShield: case Id.MirrorShield: case Id.ProgressiveShield:
                return "your uncle protects";
            case Id.FireRod:
                return "your uncle starts fires";
            case Id.IceRod:
                return "your uncle is cold as ice";
            case Id.Hammer:
                return "stop...   hammer time";
            case Id.Hookshot:
                return "your uncle is BOING";
            case Id.Bow: case Id.BowAndArrows: case Id.BowAndSilverArrows: case Id.ProgressiveBow:
                return "your uncle, robin hood";
            case Id.Boomerang: case Id.RedBoomerang:
                return "your uncle is stunning";
            case Id.Powder:
                return "your uncle and his sack";
            case Id.Bombos: case Id.Ether: case Id.Quake:
                return "your uncle collects coins";
            case Id.Lamp:
                return "your uncle has night vision";
            case Id.Shovel:
                return "your uncle digs it";
            case Id.CaneOfSomaria:
                return "your uncle makes blocks";
            case Id.CaneOfByrna:
                return "your uncle sparks";
            case Id.Cape:
                return "your uncle can hide";
            case Id.MagicMirror:
                return "your uncle is vain";
            case Id.PowerGlove: case Id.TitansMitt: case Id.ProgressiveGlove:
                return "your uncle goes back to the gym";
            case Id.BookOfMudora:
                return "your uncle can read";
            case Id.Flippers:
                return "your uncle swims";
            case Id.MoonPearl:
                return "your uncle shoots marbles";
            case Id.BugCatchingNet:
                return "your uncle catches bees";
            case Id.BlueMail: case Id.RedMail: case Id.ProgressiveArmor:
                return "your uncle tailors";
            case Id.PieceOfHeart: case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "your uncle is healthy";
            case Id.Bomb: case Id.ThreeBombs: case Id.TenBombs:
                return "your uncle believes";
            case Id.Mushroom:
                return "your uncle deals potions";
            case Id.Bottle:
                return "your uncle likes turtles";
            case Id.BottleWithRedPotion: case Id.BottleWithGreenPotion: case Id.BottleWithBluePotion:
                return "your uncle helps out";
            case Id.BottleWithGoldBee:
                return "your uncle has beetor";
            case Id.BottleWithBee:
                return "your uncle likes arthropods";
            case Id.BottleWithFairy:
                return "your uncle has a friend";
            case Id.Heart:
                return "your uncle is creepy";
            case Id.Arrow:
                return "your uncle believes in you";
            case Id.TenArrows:
                return "your uncle sews";
            case Id.SmallMagic:
                return "your uncle is magic";
            case Id.OneRupee: case Id.FiveRupees:
                return "your uncle is cheap";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "your uncle likes cash";
            case Id.OneHundredRupees: case Id.ThreeHundredRupees:
                return "your uncle is rich";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "your uncle trains ducks";
            case Id.PegasusBoots:
                return "your uncle goes fast";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "your uncle has the bomb bag";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "your uncle has the quiver";
            case Id.SilverArrowUpgrade:
                return "your uncle shaves";
            case Id.HalfMagic: case Id.QuarterMagic:
                return "your uncle is magical";
            case Id.Rupoor:
                return "your uncle collects";
            case Id.RedClock: case Id.BlueClock: case Id.GreenClock:
                return "your uncle keeps time";
            case Id.singleRNG: case Id.multiRNG:
                return "your uncle recovers";
            case Id.Triforce:
                return "your uncle wins the game";
            case Id.PowerStar: case Id.TriforcePiece:
                return "your uncle is important";
            case Id.Nothing: default:
                return "your uncle does nothing";
        }
    }

    public static string WitchCredits(Item item)
    {
        switch (item.Kind)
        {
            case Kind.Key: case Kind.BigKey:
                return "keys, keys, keys";
            case Kind.Map:
                return "shrooms find secrets";
            case Kind.Compass:
                return "shrooms for navigation";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield:
                return "fungus for slasher";
            case Id.L2Sword: case Id.MasterSword:
                return "fungus for blue slasher";
            case Id.L3Sword:
                return "fungus for red slasher";
            case Id.L4Sword:
                return "cap churned to butter";
            case Id.BlueShield:
                return "fungus for shield";
            case Id.RedShield:
                return "fungus for fire shield";
            case Id.MirrorShield:
                return "fungus for shiny shield";
            case Id.FireRod:
                return "fungus for rage-rod";
            case Id.IceRod:
                return "fungus for ice-rod";
            case Id.Hammer:
                return "stop...   hammer time";
            case Id.Hookshot:
                return "witch and tickle boy";
            case Id.Bow: case Id.BowAndArrows: case Id.BowAndSilverArrows: case Id.ProgressiveBow:
                return "witch and robin hood";
            case Id.Boomerang:
                return "fungus for puma-stick";
            case Id.RedBoomerang:
                return "fungus for return-stick";
            case Id.Powder:
                return "the witch and assistant";
            case Id.Bombos:
                return "shrooms for swirly-coin";
            case Id.Ether:
                return "shrooms for bolt-coin";
            case Id.Quake:
                return "shrooms for wavy-coin";
            case Id.Lamp:
                return "fungus for illumination";
            case Id.Shovel:
                return "can you dig it";
            case Id.CaneOfSomaria:
                return "twizzle-stick for trade";
            case Id.CaneOfByrna:
                return "spark-stick for trade";
            case Id.Cape:
                return "hood from a hood";
            case Id.MagicMirror:
                return "trades looking-glass";
            case Id.PowerGlove:
                return "fungus for gloves";
            case Id.TitansMitt:
                return "fungus for bling-gloves";
            case Id.BookOfMudora:
                return "potions for literacy";
            case Id.Flippers:
                return "shrooms let you swim";
            case Id.MoonPearl:
                return "shrooms for moon rock";
            case Id.BugCatchingNet:
                return "fungus for butterflies";
            case Id.BlueMail:
                return "the clothing store";
            case Id.RedMail:
                return "the nice clothing store";
            case Id.PieceOfHeart: case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "fungus for life";
            case Id.Bomb: case Id.ThreeBombs: case Id.TenBombs:
                return "blend fungus into bombs";
            case Id.Mushroom:
                return "my name is error";
            case Id.Bottle:
                return "tasting is not free";
            case Id.BottleWithRedPotion: case Id.BottleWithGreenPotion: case Id.BottleWithBluePotion:
                return "free samples";
            case Id.BottleWithGoldBee: case Id.BottleWithBee:
                return "insects for trade";
            case Id.BottleWithFairy:
                return "shrooms for friends";
            case Id.Heart:
                return "trading for transplant";
            case Id.Arrow:
                return "fungus for arrow";
            case Id.TenArrows:
                return "fungus for arrows";
            case Id.SmallMagic:
                return "fungus for magic";
            case Id.OneRupee: case Id.FiveRupees:
                return "buying cheap potions";
            case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "the witch buying potions";
            case Id.OneHundredRupees:
                return "buying good potions";
            case Id.ThreeHundredRupees:
                return "buying the best potions";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "duck-calls for trade";
            case Id.PegasusBoots:
                return "shrooms for speed";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "the shroom goes boom";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "witch and more arrows";
            case Id.SilverArrowUpgrade:
                return "arrow-honing service";
            case Id.HalfMagic: case Id.QuarterMagic:
                return "mekalekahi mekahiney ho";
            case Id.Rupoor:
                return "witch stole your rupees";
            case Id.RedClock:
                return "shrooms for ruby time";
            case Id.BlueClock:
                return "fungus for blue time";
            case Id.GreenClock:
                return "shrooms for green time";
            case Id.ProgressiveSword:
                return "fungus for some slasher";
            case Id.ProgressiveShield:
                return "fungus for some shield";
            case Id.ProgressiveArmor:
                return "the clothing store";
            case Id.ProgressiveGlove:
                return "fungus for gloves";
            case Id.singleRNG: case Id.multiRNG:
                return "fungus for something";
            case Id.Triforce:
                return "mushrooms win the game";
            case Id.PowerStar:
                return "the powder or the stars";
            case Id.TriforcePiece:
                return "hoarding for ganon";
            case Id.Nothing: default:
                return "mushrooms go poof";
        }
    }

    public static string ZoraCredits(Item item)
    {
        switch (item.Kind)
        {
            case Kind.Key: case Kind.BigKey:
                return "advancement for sale";
            case Kind.Map:
                return "the world for sale";
            case Kind.Compass:
                return "bearings for sale";
        }
        switch (item.Id)
        {
            case Id.L1Sword: case Id.L1SwordAndShield:
                return "sword for sale";
            case Id.L2Sword: case Id.MasterSword:
                return "glow sword for sale";
            case Id.L3Sword:
                return "flame sword for sale";
            case Id.L4Sword:
                return "butter for sale";
            case Id.BlueShield:
                return "bad defense for sale";
            case Id.RedShield:
                return "red shield for sale";
            case Id.MirrorShield:
                return "face shield for sale";
            case Id.FireRod:
                return "rage rod for sale";
            case Id.IceRod:
                return "ice cream for sale";
            case Id.Hammer:
                return "m c hammer for sale";
            case Id.Hookshot:
                return "tickle beam for sale";
            case Id.Bow: case Id.ProgressiveBow:
                return "arrow sling for sale";
            case Id.BowAndArrows:
                return "point stick for sale";
            case Id.BowAndSilverArrows:
                return "you got lucky";
            case Id.Boomerang:
                return "bent stick for sale";
            case Id.RedBoomerang:
                return "air foil for sale";
            case Id.Powder:
                return "sack for sale";
            case Id.Bombos:
                return "swirly coin for sale";
            case Id.Ether:
                return "bolt coin for sale";
            case Id.Quake:
                return "wavy coin for sale";
            case Id.Lamp:
                return "candle for sale";
            case Id.Shovel:
                return "dirt spade for sale";
            case Id.CaneOfSomaria:
                return "block stick for sale";
            case Id.CaneOfByrna:
                return "shiny stick for sale";
            case Id.Cape:
                return "red hood for sale";
            case Id.MagicMirror:
                return "your face for sale";
            case Id.PowerGlove:
                return "lift glove for sale";
            case Id.TitansMitt:
                return "carry glove for sale";
            case Id.BookOfMudora:
                return "moon runes for sale";
            case Id.Flippers:
                return "finger webs for sale";
            case Id.MoonPearl:
                return "lunar orb for sale";
            case Id.BugCatchingNet:
                return "stick web for sale";
            case Id.BlueMail:
                return "banana hat for sale";
            case Id.RedMail:
                return "purple hat for sale";
            case Id.PieceOfHeart:
                return "little love for sale";
            case Id.BossHeartContainer: case Id.HeartContainer: case Id.HeartContainerNoAnimation:
                return "love for sale";
            case Id.Bomb:
                return "firecracker for sale";
            case Id.ThreeBombs:
                return "fireworks for sale";
            case Id.TenBombs:
                return "boom boom for sale";
            case Id.Mushroom:
                return "legal potions for sale";
            case Id.Bottle:
                return "terrarium for sale";
            case Id.BottleWithRedPotion:
                return "red goo for sale";
            case Id.BottleWithGreenPotion:
                return "green goo for sale";
            case Id.BottleWithBluePotion:
                return "blue goo for sale";
            case Id.BottleWithGoldBee:
                return "beetor for sale";
            case Id.BottleWithBee:
                return "mad friend for sale";
            case Id.BottleWithFairy:
                return "friend for sale";
            case Id.Heart:
                return "affection for sale";
            case Id.Arrow:
                return "sewing needle for sale";
            case Id.TenArrows:
                return "sewing kit for sale";
            case Id.SmallMagic:
                return "alchemy for sale";
            case Id.OneRupee: case Id.FiveRupees: case Id.TwentyRupees: case Id.TwentyRupees2: case Id.FiftyRupees:
                return "life lesson for sale";
            case Id.OneHundredRupees:
                return "fair trade for sale";
            case Id.ThreeHundredRupees:
                return "good return for sale";
            case Id.OcarinaInactive: case Id.OcarinaActive:
                return "duck call for sale";
            case Id.PegasusBoots:
                return "sprint shoe for sale";
            case Id.BombUpgrade5: case Id.BombUpgrade10: case Id.BombUpgrade50:
                return "bomb boost for sale";
            case Id.ArrowUpgrade5: case Id.ArrowUpgrade10: case Id.ArrowUpgrade70:
                return "arrow boost for sale";
            case Id.SilverArrowUpgrade:
                return "sharp arrow for sale";
            case Id.HalfMagic: case Id.QuarterMagic:
                return "wizardry for sale";
            case Id.Rupoor:
                return "double loss for sale";
            case Id.RedClock:
                return "ruby clock for sale";
            case Id.BlueClock:
                return "blue clock for sale";
            case Id.GreenClock:
                return "green clock for sale";
            case Id.ProgressiveSword:
                return "some sword for sale";
            case Id.ProgressiveShield:
                return "some shield for sale";
            case Id.ProgressiveArmor:
                return "unknown hat for sale";
            case Id.ProgressiveGlove:
                return "some glove for sale";
            case Id.singleRNG: case Id.multiRNG:
                return "some item for sale";
            case Id.Triforce:
                return "game win for sale";
            case Id.PowerStar:
                return "power star for sale";
            case Id.TriforcePiece:
                return "triangle for sale";
            case Id.Nothing: default:
                return "Nothing at all";
        }
    }
}
