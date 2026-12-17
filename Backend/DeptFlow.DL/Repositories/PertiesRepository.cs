using System.Data;
using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.DAL.Database;
using DeptFlow.DTOs.Common;
using DeptFlow.DTOs.Parties.Requests;
using DeptFlow.DTOs.Parties.Responses;
using Microsoft.Data.SqlClient;

namespace DeptFlow.DL.Repositories
{
    public class PartyRepository : IPartyRepository
    {
        private readonly string _connectionString;

        private readonly DBConnectionFactory _connectionFactory;

        public PartyRepository(DBConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        public async Task<FindPartyResponseDTO> AddPartyAsync(AddPartyRequestDTO NewParty)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand("[dbo].[SP_AddNewParty]", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = (object?)NewParty.Email ?? DBNull.Value;
            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = (object?)NewParty.Phone ?? DBNull.Value;
            command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)NewParty.Notes ?? DBNull.Value;
            command.Parameters.Add("@PartyType", SqlDbType.Int).Value = NewParty.PartyType;
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = NewParty.Name;
            command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = NewParty.CreatedByUserID;


            command.Parameters.Add("@PartyID", SqlDbType.Int).Direction = ParameterDirection.Output;

            await connection.OpenAsync();
            var reader = await command.ExecuteReaderAsync();    

            return new FindPartyResponseDTO
            (
                reader.GetInt32(reader.GetOrdinal("PartyID")),
                reader.GetString(reader.GetOrdinal("Name")),
                (enPartyTypeDTO.enPartyType)reader.GetInt32(reader.GetOrdinal("PartyType")),
                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                reader.GetInt32(reader.GetOrdinal("CreatedByUserID"))
            );
        }

        public async Task<FindPartyResponseDTO> FindPartyByIDAsync([property: Range(1, int.MaxValue, ErrorMessage = "Invalid Party ID.")] int PartyID)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand("SP_FindPartyByID", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@PartyID", SqlDbType.Int).Value = PartyID;

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            await reader.ReadAsync();

            return new FindPartyResponseDTO
            (
                PartyID,
                reader.GetString(reader.GetOrdinal("Name")),
                (enPartyTypeDTO.enPartyType)reader.GetInt32(reader.GetOrdinal("PartyType")),
                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                reader.GetInt32(reader.GetOrdinal("CreatedByUserID"))
            );

        }

        public async Task<List<FindPartyResponseDTO>> FindPartyByNameAsync(string PartyName)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand("SP_FindPartyByName", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@PartyName", SqlDbType.NVarChar, 200).Value = PartyName;

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            List<FindPartyResponseDTO> PartiesList = new();

            while (await reader.ReadAsync())
            {
                PartiesList.Add(new FindPartyResponseDTO
                (
                    reader.GetInt32(reader.GetOrdinal("PartyID")),
                    reader.GetString(reader.GetOrdinal("Name")),
                    (enPartyTypeDTO.enPartyType)reader.GetInt32(reader.GetOrdinal("PartyType")),
                    reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                    reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                    reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                    reader.GetInt32(reader.GetOrdinal("CreatedByUserID"))
                ));
            }

            return PartiesList;
        }

        public async Task<FindPartyResponseDTO> UpdatePartyAsync(UpdatePartyRequestDTO PartyDTO)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand("SP_UpdateParty", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@PartyID", SqlDbType.Int).Value = PartyDTO.PartyID;
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = PartyDTO.Name ?? (object)DBNull.Value;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = PartyDTO.Email ?? (object)DBNull.Value;
            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = PartyDTO.Phone ?? (object)DBNull.Value;
            command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = PartyDTO.Notes ?? (object)DBNull.Value;

            await connection.OpenAsync();

            var reader = await command.ExecuteReaderAsync();

            return new FindPartyResponseDTO(
                reader.GetInt32(reader.GetOrdinal("PartyID")),
                reader.GetString(reader.GetOrdinal("Name")),
                (enPartyTypeDTO.enPartyType)reader.GetInt32(reader.GetOrdinal("PartyType")),
                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                reader.GetInt32(reader.GetOrdinal("CreatedByUserID"))
                );
        }

        public async Task<List<GetAllPartiesResponseDTO>> GetAllPartiesAsync(int? PartyType = null)
        {


            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand("SP_GetAllParties", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@PartyType", SqlDbType.Int).Value = PartyType;

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();


            var PartiesList = new List<GetAllPartiesResponseDTO>();

            while (await reader.ReadAsync())
            {
                PartiesList.Add(new GetAllPartiesResponseDTO
                (
                    reader.GetInt32(reader.GetOrdinal("PartyID")),
                    reader.GetString(reader.GetOrdinal("Name")),
                    (enPartyTypeDTO.enPartyType)reader.GetInt32(reader.GetOrdinal("PartyType")),
                    reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                    reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                    reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                    reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    reader.GetBoolean(reader.GetOrdinal("IsArchived"))
                ));
            }

            return PartiesList;
        }

        public async Task<bool> DeletePartyAsync(int PartyID)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand("SP_DeleteParty", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@PartyID", PartyID);

            await connection.OpenAsync();

            int RowAffected = Convert.ToInt32(await command.ExecuteNonQueryAsync());

            return RowAffected == 1;
        }
    }
}
