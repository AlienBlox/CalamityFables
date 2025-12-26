global using CalamityFables.Core;
global using CalamityFables.Helpers;
global using Microsoft.Xna.Framework;
global using Microsoft.Xna.Framework.Graphics;
global using ReLogic.Content;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using Terraria;
global using Terraria.Audio;
global using Terraria.GameContent;
global using Terraria.ID;
global using Terraria.ModLoader;
global using static Terraria.Graphics.Effects.Filters;
global using NetEasy;
global using CalamityFables.Packets;
using System.IO;
using CalamityFables.Content.Boss.SeaKnightMiniboss;
using CalamityFables.Content.NPCs.Wulfrum;

namespace CalamityFables.Core
{
    public static class FablesModCalls
    {
        public static object Call(params object[] args)
        {
            if (args is null)
                throw new ArgumentNullException(nameof(args));

            if (args.Length == 0)
                throw new ArgumentException("Arguments cannot be empty!");

            if (args[0] is not string callType)
                throw new ArgumentException("First argument needs to be a string!");


            switch (callType)
            {
                case "progression.defeatedWulfrumTrial":
                    return WulfrumNexus.CanWulfrumNexusSpawnNaturally;
                case "progression.defeatedNautilus":
                    return SirNautilusDialogue.DefeatedNautilus;
                case "progression.defeatedDesertScourge":
                    return WorldProgressionSystem.DefeatedDesertScourge;
                case "progression.defeatedCrabulon":
                    return WorldProgressionSystem.DefeatedCrabulon;
                case "progression.crabulonKillCount":
                    return WorldProgressionSystem.crabulonsDefeated;

                case "vfx.displayBossIntroCard":
                    if (!FablesConfig.Instance.BossIntroCardsActivated)
                        return false;
                    if (BossIntroScreens.currentCard != null)
                        return false;

                    if (args.Length < 9)
                        throw new ArgumentException("vfx.displayBossIntroCard needs 8 arguments (minimum) to be valid!");

                    if (args[1] is not string bossName)
                        throw new ArgumentException("First argument for vfx.displayBossIntroCard must be the boss name as a string");
                    if (args[2] is not string bossTitle)
                        throw new ArgumentException("Second argument for vfx.displayBossIntroCard must be the boss title as a string");
                    if (args[3] is not int duration)
                        throw new ArgumentException("Second argument for vfx.displayBossIntroCard must be the duration of the card in frames as an int");
                    if (args[4] is not bool flipped)
                        throw new ArgumentException("Fourth argument for vfx.displayBossIntroCard must be a bool to get the bars horizontal flip");
                    if (args[5] is not Color edgeColor)
                        throw new ArgumentException("Fifth argument for vfx.displayBossIntroCard must be the Color of the bar's borders");
                    if (args[6] is not Color titleColor)
                        throw new ArgumentException("Sixth argument for vfx.displayBossIntroCard must be the Color of the boss' title");
                    if (args[7] is not Color nameColorChroma1 || args[8] is not Color nameColorChroma2)
                        throw new ArgumentException("Seventh and eight arguments for vfx.displayBossIntroCard must be Colors of the chromatic abberation effect around the boss name");

                    BossIntroCard newCard = new BossIntroCard(bossName, bossTitle, duration, flipped, edgeColor, titleColor, nameColorChroma1, nameColorChroma2);
                    if (args.Length > 10)
                    {
                        if (args[9] is not string musicTitle || args[10] is not string composerName)
                            throw new ArgumentException("Ninth and tenth arguments for vfx.displayBossIntroCard must be the music title and composer name as a string");
                        newCard.music = new MusicTrackInfo(musicTitle, composerName);
                    }

                    BossIntroScreens.currentCard = newCard;
                    return true;

                case "world.wulfrumBunkerRect":
                    return PointOfInterestMarkerSystem.WulfrumBunkerRectangle;
                case "world.sealedChamberRect":
                    return PointOfInterestMarkerSystem.NautilusChamberRectangle;
                case "world.insideWulfrumBunker":
                    {
                        if (args[1] is Player player)
                        {
                            Rectangle bunkerBounds = PointOfInterestMarkerSystem.WulfrumBunkerRectangle;
                            bunkerBounds.Inflate(-2, -2);
                            bunkerBounds.Height += 12;
                            bunkerBounds.X *= 16;
                            bunkerBounds.Y *= 16;
                            bunkerBounds.Width *= 16;
                            bunkerBounds.Height *= 16;
                            return player.Hitbox.Intersects(bunkerBounds);
                        }
                        else if (args[1] is Point point)
                            return PointOfInterestMarkerSystem.WulfrumBunkerPos != Point.Zero && PointOfInterestMarkerSystem.WulfrumBunkerRectangle.Contains(point);
                        else
                            throw new ArgumentException("First argument for world.insideWulfrumBunker call must be a player or a Point!");
                    }
                case "world.insideSealedChamber":
                    {
                        if (args[1] is Player player)
                            return player.Hitbox.Intersects(PointOfInterestMarkerSystem.NautilusChamberWorldRectangle);
                        else if (args[1] is Point point)
                            return PointOfInterestMarkerSystem.NautilusChamberPos != Vector2.Zero && PointOfInterestMarkerSystem.NautilusChamberRectangle.Contains(point);
                        else
                            throw new ArgumentException("First argument for world.insideSealedChamber call must be a player or a Point!");
                    }
            }

            return false;
        }
    }
}