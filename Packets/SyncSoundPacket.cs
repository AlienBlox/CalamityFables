using NetEasy;

namespace CalamityFables.Packets
{
    [Serializable]
    public abstract class SyncSoundPacket : Module
    {
        private readonly int sender =-1;
        public abstract SoundStyle SyncedSound { get; }
        private Vector2 soundPosition;
        private float volume;

        public SyncSoundPacket(Vector2 pos, float vol = 1f)
        {
            sender = Main.myPlayer;
            soundPosition = pos;
            volume = vol;
        }

        protected override void Receive()
        {
            if (Main.netMode == NetmodeID.Server)
                Send(-1, sender, false);
            else
                SoundEngine.PlaySound(SyncedSound with { Volume = SyncedSound.Volume * volume }, soundPosition);
        }
    }
}