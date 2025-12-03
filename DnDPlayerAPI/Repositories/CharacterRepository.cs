using Dapper;
using DnD.Models;
using DnD.Models.DTO;
using DnDPlayerAPI.Data;
using Microsoft.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;

namespace DnDPlayerAPI.Repositories
{
    public class CharacterRepository
    {
        private readonly SqlConnection _connection;
        
        public CharacterRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task CreateCharacter(Character character)
        {
            var sql = "INSERT INTO Characters VALUES (@Id, @Name, @Race, @Class, @Level, @Alignment)";

            try
            {
                await _connection.ExecuteAsync(
                    sql, new 
                    { 
                        character.Id, character.Name, character.Race, 
                        character.Class, character.Level, 
                        character.Alignment 
                    });
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task AddSpell(Spell spell)
        {
            var sql = "INSERT INTO Spells VALUES (@CharacterId, @Name, @Level, @Range, @CastingTime, @Duration, @Description)";

            try
            {
                await _connection.ExecuteAsync(
                    sql, new
                    {
                        spell.CharacterId,spell.Name, spell.Level, 
                        spell.Range, spell.CastingTime, spell.Duration, 
                        spell.Description
                    });
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<CharacterRequestDTO>> GetAllCharacters()
        {
            var sql = @"SELECT c.Name, c.Race, c.Class, c.Level, c.Alignment, s.Name
                        FROM Characters c
                        JOIN Spells s ON c.Id = s.CharacterId;";

            try
            {
                var characters = await _connection.QueryAsync<CharacterRequestDTO, SpellResponseDTO, CharacterRequestDTO>(
                    sql, (character, spell) =>
                    {
                        if (spell.Name is null) return character;
                        character.Spells = [];
                        character.Spells.Add(spell.Name);
                        return character;
                    },
                    splitOn: "Name");

                var result = characters.GroupBy(c => c.Name).Select(g =>
                {
                    var groupedCharacter = g.First();
                    if ((g.First().Spells is not null) && (g.First().Spells.Count > 0))
                        groupedCharacter.Spells = g.Select(c => c.Spells.Single()).ToList();

                    return groupedCharacter;
                });

                return result.ToList();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
