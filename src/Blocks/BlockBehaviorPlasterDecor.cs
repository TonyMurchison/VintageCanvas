using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;
using static VintageCanvas.src.Entities.BlockEntityPalette;

namespace VintageCanvas.src.Blocks
{
    internal class BlockBehaviorPlasterDecor : BlockBehaviorDecor
    {
        public BlockBehaviorPlasterDecor(Block block) : base(block) { }

        public override bool CanAttachBlockAt(IBlockAccessor world, Block block, BlockPos pos, BlockFacing blockFace, ref EnumHandling handling, Cuboidi attachmentArea = null)
        {
            if (!(block is BlockMicroBlock
                || block.Code.PathStartsWith("roof-filled"))) //VSRoofing
            {
                handling = EnumHandling.PreventDefault;
                return false;
            }
            return base.CanAttachBlockAt(world, block, pos, blockFace, ref handling, attachmentArea);
        }
        public override bool TryPlaceBlock(IWorldAccessor world, IPlayer byPlayer, ItemStack itemstack, BlockSelection blockSel, ref EnumHandling handling, ref string failureCode)
        {
            if (!(blockSel.Block is BlockMicroBlock
                || blockSel.Block.Code.PathStartsWith("roof-filled"))) //VSRoofing
            {
                failureCode = "blocknotchiseled";
                handling = EnumHandling.PreventDefault;
                return false;
            }
            else {
                return base.TryPlaceBlock(world, byPlayer, itemstack, blockSel, ref handling, ref failureCode); 
            }
        }
    }
}
