using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface IConceptoRepository
{
    List<ConceptoSalarial> ObtenerTodos(bool soloActivos = false);
    ConceptoSalarial? ObtenerPorId(int id);
    bool ExisteNombre(string nombre, int? excluirId = null);
    void Agregar(ConceptoSalarial concepto);
    void Actualizar(ConceptoSalarial concepto);
    void Eliminar(int id);
}