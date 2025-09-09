using Microsoft.AspNetCore.Mvc;
using ortakLibrary; 
using KomutIsleme.Controllers; 

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly CustomerRepository _repository;

    public CustomersController(CustomerRepository repository)
    {
        _repository = repository;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<DTO.CustomerDto>>> GetCustomers()
    {
        var customers = await _repository.GetAllCustomersAsync();

        var dtoList = customers.Select(c => new DTO.CustomerDto
        {
            cus_ID = c.cus_ID,
            CusName = c.CusName,
            TCVKN = c.TCVKN
        }).ToList();

        return Ok(dtoList);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<DTO.CustomerWithReportsDto>> GetCustomer(int id)
    {
        var customer = await _repository.GetLogoInfoAsync(id);

        if (customer == null)
        {
            return NotFound("Müşteri bulunamadı.");
        }

        return Ok(customer);
    }

    // POST: api/customers
    // Yeni bir müşteri oluşturur
    [HttpPost]
    public async Task<ActionResult<DTO.CustomerDto>> PostCustomer([FromBody] DTO.CustomerCreateDto customerDto)
    {
        if (customerDto == null)
            return BadRequest("Müşteri verisi boş olamaz.");

        // Entity'ye dönüştür
        var customer = new LogoInfo
        {
            CusName = customerDto.CusName,
            TCVKN = customerDto.TCVKN
        };

        var createdCustomer = await _repository.AddCustomerAsync(customer);

        // Geri dönüş için CustomerDto kullanıyoruz
        var resultDto = new DTO.CustomerDto
        {
            cus_ID = createdCustomer.cus_ID,
            CusName = createdCustomer.CusName,
            TCVKN = createdCustomer.TCVKN
        };

        return CreatedAtAction(nameof(GetCustomer), new { id = resultDto.cus_ID }, resultDto);
    }


    // PUT: api/customers/5
    // Mevcut bir müşteriyi günceller
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCustomer(int id, [FromBody] DTO.CustomerUpdateDto customerDto)
    {
        var existingCustomer = await _repository.GetLogoInfoAsync(id);
        if (existingCustomer == null)
            return NotFound("Müşteri bulunamadı.");

        // Güncelleme
        existingCustomer.CusName = customerDto.CusName;
        existingCustomer.TCVKN = customerDto.TCVKN;

        await _repository.UpdateCustomerAsync(existingCustomer);

        return NoContent();
    }


    // DELETE: api/customers/5
    // Bir müşteriyi siler
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var success = await _repository.DeleteCustomerAsync(id);

        if (!success)
        {
            return NotFound("Silinecek müşteri bulunamadı.");
        }

        return NoContent();
    }

    [HttpGet("by-tckn/{tckn}")]
    public async Task<IActionResult> GetCustomerByTckn(string tckn)
    {
        var customer = await _repository.GetCustomerByTcknAsync(tckn);
        if (customer == null)
        {
            return NotFound($"TCKN '{tckn}' ile kayıtlı müşteri bulunamadı.");
        }
        return Ok(customer);
    }


}

