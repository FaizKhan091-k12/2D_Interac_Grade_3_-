using UnityEngine;

public class AudioManager : MonoBehaviour
{
   [SerializeField] private AudioSource audioSourc_Pop;
   [SerializeField] private AudioClip pop,woosh;


   public void PlayPop()
   {
      if (pop != null && !audioSourc_Pop.isPlaying)
      {
         audioSourc_Pop.Stop();
         audioSourc_Pop.PlayOneShot(pop);
         
      }     
   }

   public void PlayWoosh()
   {
      if (woosh != null && !audioSourc_Pop.isPlaying)
         audioSourc_Pop.PlayOneShot(woosh);
   }
}
