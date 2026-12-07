using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    [SerializeField] private GameObject sound;
    [SerializeField] private AudioClip main, combat;
    private AudioSource music;
    private void Start()
    {
        music = GetComponent<AudioSource>();
        music.loop = true;
    }
    public void PlayClip(AudioClip clip, float pitch)
    {
        GameObject curClip = Instantiate(sound);
        curClip.GetComponent<AudioSource>().pitch = pitch;
        curClip.GetComponent<AudioSource>().PlayOneShot(clip);
    }
    public void CombatMusic()
    {
        music.clip = combat;
        music.Play();
    }
    public void MainMusic()
    {
        music.clip = main;
        music.Play();
    }
}
