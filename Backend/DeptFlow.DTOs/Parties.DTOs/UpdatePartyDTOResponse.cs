using DeptFlow.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeptFlow.DTOs.Parties.DTOs
{
        public class UpdatePartyDTOResponse
        {
            public UpdatePartyDTOResponse(int? PartyID,string Name,string? Email, string? Phone, string? Notes)
            {
                this.PartyID = PartyID;
                this.Email = Email;
                this.Phone = Phone;
                this.Notes = Notes;
                this.Name = Name;
            }

            public int? PartyID { get; set; }
            public string Name { get; set; }
            public string? Email { get; set; }

            public string? Phone { get; set; }

            public string? Notes { get; set; }
        }
}
