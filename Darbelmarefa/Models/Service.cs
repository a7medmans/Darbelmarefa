using System;

namespace Darbelmarefa.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? SubjectId { get; set; } // مرتبط بالمادة (اختياري)
        public int? StageId { get; set; } // مرتبط بالمرحلة (اختياري)
        public bool IsDefault { get; set; } = false; // افتراضي
    }
}