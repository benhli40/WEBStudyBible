using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class NoteService
    {
        private static List<NoteEntry> notes =
            NoteStorageService.LoadNotes();

        public static List<NoteEntry> GetAllNotes()
        {
            return notes
                .OrderByDescending(n => n.UpdatedAt)
                .ToList();
        }

        public static List<NoteEntry> GetNotesForReference(string reference)
        {
            return notes
                .Where(n =>
                    !string.IsNullOrWhiteSpace(n.Reference) &&
                    n.Reference.Trim().Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(n => n.UpdatedAt)
                .ToList();
        }

        public static void SaveNote(NoteEntry note)
        {
            NoteEntry? existing = notes.FirstOrDefault(n => n.Id == note.Id);

            if (existing == null)
            {
                note.CreatedAt = DateTime.Now;
                note.UpdatedAt = DateTime.Now;
                notes.Add(note);
            }
            else
            {
                existing.Title = note.Title;
                existing.Reference = note.Reference;
                existing.Body = note.Body;
                existing.UpdatedAt = DateTime.Now;
            }

            SaveChanges();
        }

        public static void DeleteNote(NoteEntry note)
        {
            notes.RemoveAll(n => n.Id == note.Id);
            SaveChanges();
        }

        public static void SaveChanges()
        {
            NoteStorageService.SaveNotes(notes);
        }

        public static string GetStoragePath()
        {
            return NoteStorageService.GetStoragePath();
        }
    }
}
