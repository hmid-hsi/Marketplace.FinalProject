using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Domain.Frameworks.Abstracts;

namespace Domain.Aggregates.FindingAggregates
{
    public class FindingType : IEntity<int>, IDbSetEntity , ITitledEntity , IDescribedEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //Keys
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public FindingType Parent { get; set; }

        //Fields
        public string Title { get; set; }
        public string Description { get; set; }

        //Navigation Properties
        public ICollection<FindingType> FindingTypes { get; set; }
    }
}
