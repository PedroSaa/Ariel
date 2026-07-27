using DocFlow.Api.Filters;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarCatalogoSubcategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeTiptar;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearCatalogoSubcategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeTiptar;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarCatalogoSubcategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeTiptar;
using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetCatalogoSubcategoria;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeTiptar;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListCatalogoCategorias;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListCatalogoSubcategorias;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeCorfors;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFordocs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeForplas;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeTiptar;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/admin/catalogos-legado")]
[Authorize]
[RequireMfa]
[Obsolete("Use dedicated controllers under api/admin/catalogos/ instead.")]
public class AdminCatalogosLegadoController : ControllerBase
{
    private readonly ISender _mediator;

    public AdminCatalogosLegadoController(ISender mediator) => _mediator = mediator;

    [HttpGet("categorias")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<CatalogoCategoriaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCategorias(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListCatalogoCategoriasQuery(), ct);
        return Ok(result);
    }

    [HttpGet("categorias/{catCod:int}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(CatalogoCategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategoria(int catCod, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetCatalogoCategoriaQuery(catCod), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("categorias")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(CatalogoCategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateCategoria([FromBody] CrearCatalogoCategoriaRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearCatalogoCategoriaCommand(req.CatCod, req.CatDesc), ct);
            return CreatedAtAction(nameof(GetCategoria), new { catCod = result.CatCod }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("categorias/{catCod:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCategoria(int catCod, [FromBody] ActualizarCatalogoCategoriaRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarCatalogoCategoriaCommand(catCod, req.CatDesc), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("categorias/{catCod:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteCategoria(int catCod, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarCatalogoCategoriaCommand(catCod), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpGet("subcategorias")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<CatalogoSubcategoriaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListSubcategorias([FromQuery] int? catCod = null, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new ListCatalogoSubcategoriasQuery(catCod), ct);
        return Ok(result);
    }

    [HttpGet("subcategorias/{catCod:int}/{idSubcategoria:int}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(CatalogoSubcategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubcategoria(int catCod, int idSubcategoria, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetCatalogoSubcategoriaQuery(catCod, checked((short)idSubcategoria)), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("subcategorias")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(CatalogoSubcategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateSubcategoria([FromBody] CrearCatalogoSubcategoriaRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearCatalogoSubcategoriaCommand(req.CatCod, req.IdSubcategoria, req.SubcatNombre, req.SubcatDescripcion), ct);
            return CreatedAtAction(nameof(GetSubcategoria), new { catCod = result.CatCod, idSubcategoria = result.IdSubcategoria }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("subcategorias/{catCod:int}/{idSubcategoria:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSubcategoria(int catCod, int idSubcategoria, [FromBody] ActualizarCatalogoSubcategoriaRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarCatalogoSubcategoriaCommand(catCod, checked((short)idSubcategoria), req.SubcatNombre, req.SubcatDescripcion), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("subcategorias/{catCod:int}/{idSubcategoria:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSubcategoria(int catCod, int idSubcategoria, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarCatalogoSubcategoriaCommand(catCod, checked((short)idSubcategoria)), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("clasificaciones")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeClasegDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListClasificaciones(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeClasegQuery(), ct);
        return Ok(result);
    }

    [HttpGet("clasificaciones/{dfClasif:int}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeClasegDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClasificacion(int dfClasif, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeClasegQuery(checked((short)dfClasif)), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("clasificaciones")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeClasegDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateClasificacion([FromBody] CrearSeClasegRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeClasegCommand(req.DFClasif, req.DFNCLASIF, req.DFDClasif), ct);
            return CreatedAtAction(nameof(GetClasificacion), new { dfClasif = result.DFClasif }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("clasificaciones/{dfClasif:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateClasificacion(int dfClasif, [FromBody] ActualizarSeClasegRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeClasegCommand(checked((short)dfClasif), req.DFNCLASIF, req.DFDClasif), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("clasificaciones/{dfClasif:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteClasificacion(int dfClasif, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeClasegCommand(checked((short)dfClasif)), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("formas-envio")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeFormaEnvioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListFormasEnvio(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeFormaEnvioQuery(), ct);
        return Ok(result);
    }

    [HttpGet("formas-envio/{idFormaEnvio:int}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeFormaEnvioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFormaEnvio(int idFormaEnvio, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeFormaEnvioQuery(checked((short)idFormaEnvio)), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("formas-envio")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeFormaEnvioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFormaEnvio([FromBody] CrearSeFormaEnvioRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeFormaEnvioCommand(req.IdFormaEnvio, req.FormaEnvio), ct);
            return CreatedAtAction(nameof(GetFormaEnvio), new { idFormaEnvio = result.IdFormaEnvio }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("formas-envio/{idFormaEnvio:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFormaEnvio(int idFormaEnvio, [FromBody] ActualizarSeFormaEnvioRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeFormaEnvioCommand(checked((short)idFormaEnvio), req.FormaEnvio), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("formas-envio/{idFormaEnvio:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFormaEnvio(int idFormaEnvio, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeFormaEnvioCommand(checked((short)idFormaEnvio)), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("formatos-documento")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeFordocDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListFormatosDocumento(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeFordocQuery(), ct);
        return Ok(result);
    }

    [HttpGet("formatos-documento/{tipoCod:int}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeFordocDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFormatoDocumento(int tipoCod, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeFordocQuery(checked((short)tipoCod)), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("formatos-documento")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeFordocDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFormatoDocumento([FromBody] CrearSeFordocRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeFordocCommand(req.TipoCod, req.TipoRec, req.TipoInt, req.TipoDesc, req.CorrN, req.CorrFecha, req.TipoEnv, req.SeFordocVistaI, req.SeFordocVistaE, req.SeFordocVistaR, req.SeFordocFormatoNum), ct);
            return CreatedAtAction(nameof(GetFormatoDocumento), new { tipoCod = result.TipoCod }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("formatos-documento/{tipoCod:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFormatoDocumento(int tipoCod, [FromBody] ActualizarSeFordocRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeFordocCommand(checked((short)tipoCod), req.TipoRec, req.TipoInt, req.TipoDesc, req.CorrN, req.CorrFecha, req.TipoEnv, req.SeFordocVistaI, req.SeFordocVistaE, req.SeFordocVistaR, req.SeFordocFormatoNum), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("formatos-documento/{tipoCod:int}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFormatoDocumento(int tipoCod, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeFordocCommand(checked((short)tipoCod)), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("plantillas")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeForplaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPlantillas(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeForplaQuery(), ct);
        return Ok(result);
    }

    [HttpGet("plantillas/{codForm}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeForplaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlantilla(string codForm, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeForplaQuery(codForm), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("plantillas")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeForplaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePlantilla([FromBody] CrearSeForplaRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeForplaCommand(req.CodForm, req.Usucod, req.TipoCod, req.NomForm, req.BlobForm, req.SisForm, req.ObsForm, req.ExtForm, req.Alto, req.Ancho), ct);
            return CreatedAtAction(nameof(GetPlantilla), new { codForm = result.CodForm }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("plantillas/{codForm}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePlantilla(string codForm, [FromBody] ActualizarSeForplaRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeForplaCommand(codForm, req.TipoCod, req.NomForm, req.BlobForm, req.SisForm, req.ObsForm, req.ExtForm, req.Alto, req.Ancho), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("plantillas/{codForm}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePlantilla(string codForm, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeForplaCommand(codForm), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("correlativos")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeCorforDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCorrelativos(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeCorforQuery(), ct);
        return Ok(result);
    }

    [HttpGet("correlativos/{corrTip}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeCorforDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCorrelativo(string corrTip, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeCorforQuery(corrTip), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("correlativos")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeCorforDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateCorrelativo([FromBody] CrearSeCorforRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeCorforCommand(req.CorrTip, req.CorrNro, req.CorrDes, req.CorrFch), ct);
            return CreatedAtAction(nameof(GetCorrelativo), new { corrTip = result.CorrTip }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("correlativos/{corrTip}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCorrelativo(string corrTip, [FromBody] ActualizarSeCorforRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeCorforCommand(corrTip, req.CorrNro, req.CorrDes, req.CorrFch), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("correlativos/{corrTip}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCorrelativo(string corrTip, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeCorforCommand(corrTip), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("acciones-tarea")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeTiptarDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAccionesTarea(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeTiptarQuery(), ct);
        return Ok(result);
    }

    [HttpGet("acciones-tarea/{dftaccion}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeTiptarDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAccionTarea(string dftaccion, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeTiptarQuery(dftaccion), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("acciones-tarea")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeTiptarDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAccionTarea([FromBody] CrearSeTiptarRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeTiptarCommand(req.DFTACCION, req.DFTACOBSV, req.DFTACDESC), ct);
            return CreatedAtAction(nameof(GetAccionTarea), new { dftaccion = result.DFTACCION }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("acciones-tarea/{dftaccion}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAccionTarea(string dftaccion, [FromBody] ActualizarSeTiptarRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeTiptarCommand(dftaccion, req.DFTACOBSV, req.DFTACDESC), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("acciones-tarea/{dftaccion}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAccionTarea(string dftaccion, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeTiptarCommand(dftaccion), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}

public record CrearCatalogoCategoriaRequest(int CatCod, string CatDesc);
public record ActualizarCatalogoCategoriaRequest(string CatDesc);
public record CrearCatalogoSubcategoriaRequest(int CatCod, short IdSubcategoria, string SubcatNombre, string? SubcatDescripcion);
public record ActualizarCatalogoSubcategoriaRequest(string SubcatNombre, string? SubcatDescripcion);
public record CrearSeClasegRequest(short DFClasif, string DFNCLASIF, string DFDClasif);
public record ActualizarSeClasegRequest(string DFNCLASIF, string DFDClasif);
public record CrearSeFormaEnvioRequest(short IdFormaEnvio, string FormaEnvio);
public record ActualizarSeFormaEnvioRequest(string FormaEnvio);
public record CrearSeFordocRequest(short TipoCod, short TipoRec, short TipoInt, string TipoDesc, int CorrN, DateTime CorrFecha, int? TipoEnv = null, short SeFordocVistaI = 0, short SeFordocVistaE = 0, short SeFordocVistaR = 0, string? SeFordocFormatoNum = null);
public record ActualizarSeFordocRequest(short TipoRec, short TipoInt, string TipoDesc, int CorrN, DateTime CorrFecha, int? TipoEnv = null, short SeFordocVistaI = 0, short SeFordocVistaE = 0, short SeFordocVistaR = 0, string? SeFordocFormatoNum = null);
public record CrearSeForplaRequest(string CodForm, string Usucod, short? TipoCod, string NomForm, byte[] BlobForm, string SisForm, string? ObsForm, string ExtForm, double? Alto = null, double? Ancho = null);
public record ActualizarSeForplaRequest(short? TipoCod, string NomForm, byte[] BlobForm, string SisForm, string? ObsForm, string ExtForm, double? Alto = null, double? Ancho = null);
public record CrearSeCorforRequest(string CorrTip, int CorrNro, string CorrDes, DateTime CorrFch);
public record ActualizarSeCorforRequest(int CorrNro, string CorrDes, DateTime CorrFch);
public record CrearSeTiptarRequest(string DFTACCION, string? DFTACOBSV = null, string? DFTACDESC = null);
public record ActualizarSeTiptarRequest(string? DFTACOBSV = null, string? DFTACDESC = null);
