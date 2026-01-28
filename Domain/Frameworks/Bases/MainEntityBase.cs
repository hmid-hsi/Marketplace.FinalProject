using System;
using System.Collections.Generic;
using System.Text;
using Domain.Frameworks.Abstracts;

namespace Domain.Frameworks.Bases
{
    public class MainEntityBase : IMainEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DateCreatedLatin { get; set; }
        public string DateCreatedPersian { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DateSoftDeletedLatin { get; set; }
        public string DateSoftDeletedPersian { get; set; }
    }
}
