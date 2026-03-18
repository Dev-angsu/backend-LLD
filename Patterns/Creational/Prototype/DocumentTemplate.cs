using System;

namespace DesignPatternsAPI.Patterns.Creational.Prototype
{
    /// <summary>
    /// Prototype Pattern: Specify the kinds of objects to create using a prototypical instance, 
    /// and create new objects by copying this prototype.
    /// Use Case: Creating a base legal contract document template and cloning it for specific clients
    /// rather than creating standard template fields from scratch every time.
    /// </summary>
    
    // Abstract Prototype
    public abstract class DocumentPrototype
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        // Clone method that all deep/shallow copiers must implement
        public abstract DocumentPrototype Clone();
    }

    // The Subcomponent that demonstrates deep vs shallow copies
    public class Signatory
    {
        public string Name { get; set; } = string.Empty;
        public DateTime SignedDate { get; set; }
    }

    // Concrete Prototype
    public class ContractDocument : DocumentPrototype
    {
        public Signatory ClientSignatory { get; set; }
        public decimal ContractValue { get; set; }

        public ContractDocument()
        {
            ClientSignatory = new Signatory();
        }

        public override DocumentPrototype Clone()
        {
            // Shallow Copy: The primitive fields are copied by value. 
            // The reference fields (like ClientSignatory) are copied by reference!
            // meaning both original and clone would point to the SAME Signatory object.
            var clone = (ContractDocument)this.MemberwiseClone();

            // To make it a Deep Copy, we explicitly must clone reference objects:
            clone.ClientSignatory = new Signatory
            {
                Name = this.ClientSignatory.Name,
                SignedDate = this.ClientSignatory.SignedDate
            };
            
            // To simulate the 'newness' of the cloned document
            clone.Title = this.Title + " (Clone)";

            return clone;
        }
    }
}
