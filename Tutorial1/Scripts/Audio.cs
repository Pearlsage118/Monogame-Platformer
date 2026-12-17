using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;
using System.Threading;

namespace Tutorial1.Scripts
{
    public class Audio
    {
        private List<SoundEffectInstance> effectInstances;
        private List<Song> songs;

        public Audio(ContentManager content)
        {
            LoadContent(content);
        }
        public void LoadContent(ContentManager content)
        {
            // LoadContent(cm)
            List<SoundEffect> sfx = new List<SoundEffect>();
            effectInstances = new List<SoundEffectInstance>();
            sfx.Add(content.Load<SoundEffect>(@"footstep_concrete_003"));
            sfx.Add(content.Load<SoundEffect>(@"Jump"));
            sfx.Add(content.Load<SoundEffect>(@"error3"));
            sfx.Add(content.Load<SoundEffect>(@"footstep08"));
            sfx.Add(content.Load<SoundEffect>(@"PlayerFire"));
            sfx.Add(content.Load<SoundEffect>(@"CoinSFX"));
            sfx.Add(content.Load<SoundEffect>(@"LoseLife"));
            sfx.Add(content.Load<SoundEffect>(@"Health"));

            for (int sfxnum= 0; sfxnum< sfx.Count; sfxnum++)
            {
                effectInstances.Add(sfx[sfxnum].CreateInstance());
            }
            
            songs = new List<Song>();
            Song gameSong = content.Load<Song>("Farm Frolics");
            songs.Add(gameSong);
            gameSong = content.Load<Song>("Caves");
            songs.Add(gameSong);
            gameSong = content.Load<Song>("Sad Descent");
            songs.Add(gameSong);
            gameSong = content.Load<Song>("winSong");
            songs.Add(gameSong);

        }

        public void PlaySFX(float volume, int effectNum)
        {
            effectInstances[effectNum].Volume = volume;
            effectInstances[effectNum].Play();
        }
        public void PlaySong(int index, bool isRepeating)
        {
            MediaPlayer.IsRepeating = isRepeating;
            MediaPlayer.Play(songs[index]);
        }

    }
}
