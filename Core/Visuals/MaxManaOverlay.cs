using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Net.Mime;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.ModLoader;

namespace CalamityFables.Core
{
    public class MaxManaOverlay : ModResourceOverlay
    {
        private enum ResourceType
        {
            Classic,            //Classic star
            Fancy,          //Fancy star
            BarPanel,           //Corner of the bar UI
            BarFill,            //Fill in the bar
            Other
        }

        #region Loading the vanilla textures we compare it to
        private static Asset<Texture2D> Fancy_Star;
        private static Asset<Texture2D> Bars_PanelRight;
        private static Asset<Texture2D> Bars_Fill;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                Fancy_Star = Main.Assets.Request<Texture2D>("Images/UI/PlayerResourceSets/FancyClassic/Star_Fill");
                Bars_PanelRight = Main.Assets.Request<Texture2D>("Images/UI/PlayerResourceSets/HorizontalBars/MP_Panel_Right");
                Bars_Fill = Main.Assets.Request<Texture2D>("Images/UI/PlayerResourceSets/HorizontalBars/MP_Fill");
            }
        }
        #endregion


        private static Asset<Texture2D> OutlineAsset;
        private static Asset<Texture2D> StarOverlayAsset;
        private static Color OverlayColor;
        public static float CurrentOverlayPriority;
        private static float MaxManaEffectOpacity;

        /// <summary>
        /// Sets a max mana overlay for the resource bars with the provided textures
        /// </summary>
        /// <param name="overlay">Texture drawn over the final star in the resource bar</param>
        /// <param name="outline">Texture drawn around the final few stars as a glowing pulsing outline</param>
        /// <param name="priority">Priority for this overlay in case multiple overlays try to draw at once</param>
        public static void SetOverlay(Asset<Texture2D> overlay, Asset<Texture2D> outline, Color color, float priority = 1f)
        {
            if (priority < CurrentOverlayPriority)
                return;
            CurrentOverlayPriority = priority;
            OutlineAsset = outline;
            StarOverlayAsset = overlay;
            OverlayColor = color;
        }

        private static bool DrawOverlay = false;
        public override bool PreDrawResourceDisplay(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife, ref Color textColor, out bool drawText)
        {
            //only draw if max mana and not drawing life
            DrawOverlay = snapshot.Mana == snapshot.ManaMax && !drawingLife && CurrentOverlayPriority > 0;

            //If we're drawing mana but the overlay opacity is zero we fade the opacity down
            if (!DrawOverlay && !drawingLife)
                MaxManaEffectOpacity = 0f;
            else if (DrawOverlay && MaxManaEffectOpacity < 1f)
            {
                MaxManaEffectOpacity = Math.Max(0.4f, MaxManaEffectOpacity);
                MaxManaEffectOpacity += 0.06f;
                if (MaxManaEffectOpacity > 1f)
                    MaxManaEffectOpacity = 1f;
            }

            drawText = true;
            return true;
        }


        public override void PostDrawResource(ResourceOverlayDrawContext context)
        {
            if (!DrawOverlay)
                return;

            bool lastStar = context.resourceNumber == context.snapshot.AmountOfManaStars - 1;
            //int countFromLastStar = context.snapshot.AmountOfManaStars - (context.resourceNumber + 1);
            float outlineOpacity = 1f;
            if (context.DisplaySet is HorizontalBarsPlayerResourcesDisplaySet)
                lastStar = false;

            ResourceType assetType = GetAssetType(context.texture);

            //Don't draw if not the asset we care about, or in the case of fancy & classic, if we're past the 6 stars at te end of the bar
            if (assetType == ResourceType.Other)
                return;

            switch (assetType)
            {
                case ResourceType.Classic:
                case ResourceType.Fancy:
                case ResourceType.BarPanel:

                    if (assetType == ResourceType.BarPanel)
                    {
                        lastStar = true;
                        outlineOpacity = 1f;
                        context.position.X += 20;
                        context.position.Y += 4;
                    }

                    Color colorCache = context.color;
                    context.texture = StarOverlayAsset;

                    //Draw the star itself
                    if (lastStar)
                    {
                        context.source = context.texture.Frame(1, 3, 0, 0, 0, -2);
                        context.color *= MaxManaEffectOpacity;
                        context.Draw();
                    }
                    //overlay ontop of nonfinal stars
                    else
                    {
                        context.color = OverlayColor;
                        context.color *= 0.7f + 0.3f * (float)Math.Sin(context.resourceNumber * 0.8f - Main.GlobalTimeWrappedHourly * 3f);
                        context.color *= MaxManaEffectOpacity;
                        context.source = context.texture.Frame(1, 3, 0, assetType == ResourceType.Fancy ? 1 : 2, 0, -2);
                        context.Draw();
                    }

                    context.color = colorCache;

                    //Frame 0: Classic/Bars outline for the final star
                    //Frame 1: Fancy outline for the final star
                    //Frame 2: Fancy outline for the not final stars, with a hole at the bottom since the stars overlap one another
                    //Frame 3: Classic outline for the not final stars, since the classic stars are shaped slightly differently
                    int frame = assetType != ResourceType.Fancy ? (lastStar ? 0 : 3) : (lastStar ? 1 : 2);
                    context.texture = OutlineAsset;
                    context.position -= Vector2.One * 2;
                    context.source = OutlineAsset.Value.Frame(1, 4, 0, frame, 0, -2);
                    context.color *= outlineOpacity; 
                    context.color *= MaxManaEffectOpacity;
                    context.Draw();
                    break;
                case ResourceType.BarFill:
                    context.texture = StarOverlayAsset;
                    context.source = new Rectangle(5, 35, 12, 10);
                    context.color = OverlayColor;
                    context.color *= 0.7f + 0.3f * (float)Math.Sin(context.resourceNumber * 0.8f + Main.GlobalTimeWrappedHourly * 3f);
                    context.color *= MaxManaEffectOpacity;
                    context.Draw();
                    break;
            }
        }


        private static ResourceType GetAssetType(Asset<Texture2D> asset)
        {
            if (asset == TextureAssets.Mana)
                return ResourceType.Classic;
            if (asset == Fancy_Star)
                return ResourceType.Fancy;
            if (asset == Bars_Fill)
                return ResourceType.BarFill;
            if (asset == Bars_PanelRight)
                return ResourceType.BarPanel;
            return ResourceType.Other;
        }
    }
}