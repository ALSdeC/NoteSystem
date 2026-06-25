using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class NoteManager : NetworkBehaviour
{
    public static NoteManager Instance;

    [Header("Database")]
    public NoteDatabase database;

    [Header("Multiplayer Collected Notes")]
    public NetworkList<int> collectedNoteIDs = new NetworkList<int>();

    private readonly List<int> localCollectedNoteIDs = new List<int>();

    public event Action OnCollectedNotesChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (database == null)
            Debug.LogError("[NoteManager] NoteDatabase not assigned!!");
    }

    public override void OnNetworkSpawn()
    {
        if (GameSession.IsMultiplayer)
            collectedNoteIDs.OnListChanged += OnNetworkListChanged;
    }

    public override void OnNetworkDespawn()
    {
        if (GameSession.IsMultiplayer)
            collectedNoteIDs.OnListChanged -= OnNetworkListChanged;

        base.OnNetworkDespawn();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();

        if (Instance == this)
            Instance = null;
    }

    private void OnNetworkListChanged(NetworkListEvent<int> changeEvent)
    {
        OnCollectedNotesChanged?.Invoke();
    }

    public bool IsCollected(int noteID)
    {
        if (GameSession.IsMultiplayer)
            return collectedNoteIDs.Contains(noteID);

        return localCollectedNoteIDs.Contains(noteID);
    }

    public bool TryCollectLocalNote(int noteID)
    {
        if (GameSession.IsMultiplayer)
        {
            Debug.LogWarning("[NoteManager] TryCollectLocalNote was called in multiplayer.");
            return false;
        }

        if (localCollectedNoteIDs.Contains(noteID))
            return false;

        localCollectedNoteIDs.Add(noteID);

        Debug.Log($"[NoteManager] Local note collected: {noteID}");

        OnCollectedNotesChanged?.Invoke();

        return true;
    }

    public bool TryCollectNetworkNote(int noteID)
    {
        if (!GameSession.IsMultiplayer)
        {
            Debug.LogWarning("[NoteManager] TryCollectNetworkNote was called in single-player.");
            return false;
        }

        if (!IsServer)
        {
            Debug.LogWarning("[NoteManager] Only the server can register network notes.");
            return false;
        }

        if (collectedNoteIDs.Contains(noteID))
            return false;

        collectedNoteIDs.Add(noteID);

        Debug.Log($"[NoteManager] Network note collected: {noteID}");

        return true;
    }

    public NoteData GetNoteByID(int noteID)
    {
        if (database == null)
        {
            Debug.LogError("[NoteManager] Database not found.");
            return null;
        }

        return database.GetNoteByID(noteID);
    }

    public List<NoteData> GetCollectedNotesOrdered()
    {
        if (database == null)
            return new List<NoteData>();

        return database.allNotes
            .Where(note => note != null && IsCollected(note.noteID))
            .OrderBy(note => note.noteID)
            .ToList();
    }

    public void ClearCollectedNotes()
    {
        if (GameSession.IsMultiplayer)
        {
            if (!IsServer)
                return;

            collectedNoteIDs.Clear();
        }
        else
        {
            localCollectedNoteIDs.Clear();
            OnCollectedNotesChanged?.Invoke();
        }
    }

}
