using UnityEngine;

[CreateAssetMenu(menuName = "Game/Note")]
public class NoteData : ScriptableObject
{
    public int noteID;
    public GameChapter chapter;

    [Header("Language Keys")]
    public string Author;
    public string Date;
    public string titleKey;
    public string contentKey;
}