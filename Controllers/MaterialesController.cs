using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("[controller]")]
public class MaterialesController : ControllerBase
{
    private readonly IMaterialRepositorio _repositorio;

    public MaterialesController(IMaterialRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpGet]
    public List<Material> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    [HttpGet("{id}")]
    public ActionResult<Material> ObtenerPorId(int id)
    {
        Material? material = _repositorio.ObtenerPorId(id);

        if (material == null)
        {
            return NotFound();
        }

        return material;
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        bool borrado = _repositorio.Eliminar(id);

        if (!borrado)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost]
    public ActionResult<Material> Agregar(Material material)
    {
        try
        {
            _repositorio.Agregar(material);
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return Conflict($"Ya existe un material con el código '{material.Codigo}'");
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id = material.Id }, material);
    }
    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, Material material)
    {
        Material? existente = _repositorio.ObtenerPorId(id);

        if (existente == null)
        {
            return NotFound();
        }

        if (existente.GetType() != material.GetType())
        {
            return BadRequest("No se puede cambiar el tipo de un material");
        }

        material.Id = id;

        try
        {
            bool actualizado = _repositorio.Actualizar(material);

            if (!actualizado)
            {
                return NotFound();
            }
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return Conflict($"Ya existe otro material con el código '{material.Codigo}'");
        }

        return NoContent();
    }
}