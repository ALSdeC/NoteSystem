using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Note Database")]
public class NoteDatabase : ScriptableObject
{
    public List<NoteData> allNotes;

    public NoteData GetNoteByID(int noteID)
    {
        return allNotes.Find(note => note != null && note.noteID == noteID);
    }
}
