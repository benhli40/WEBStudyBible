using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class ReferenceService
    {
        private static List<ReferenceEntry> references =
            ReferenceStorageService.LoadReferences();

        public static List<ReferenceEntry> GetAllReferences()
        {
            return references
                .OrderBy(r => r.SourceReference)
                .ThenBy(r => r.TargetReference)
                .ToList();
        }

        public static List<ReferenceEntry> GetReferencesForSource(string sourceReference)
        {
            return references
                .Where(r =>
                    !string.IsNullOrWhiteSpace(r.SourceReference) &&
                    r.SourceReference.Trim().Equals(sourceReference.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.TargetReference)
                .ToList();
        }

        public static void SaveReference(ReferenceEntry reference)
        {
            ReferenceEntry? existing =
                references.FirstOrDefault(r => r.Id == reference.Id);

            if (existing == null)
            {
                reference.CreatedAt = DateTime.Now;
                reference.UpdatedAt = DateTime.Now;
                references.Add(reference);
            }
            else
            {
                existing.SourceReference = reference.SourceReference;
                existing.TargetReference = reference.TargetReference;
                existing.Note = reference.Note;
                existing.UpdatedAt = DateTime.Now;
            }

            SaveChanges();
        }

        public static void DeleteReference(ReferenceEntry reference)
        {
            references.RemoveAll(r => r.Id == reference.Id);
            SaveChanges();
        }

        public static void SaveChanges()
        {
            ReferenceStorageService.SaveReferences(references);
        }

        public static string GetStoragePath()
        {
            return ReferenceStorageService.GetStoragePath();
        }
    }
}
