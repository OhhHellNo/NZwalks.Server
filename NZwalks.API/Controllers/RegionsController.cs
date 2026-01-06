using Microsoft.AspNetCore.Mvc;
using NZwalks.API.Data;
using NZwalks.API.Models.Domains;
using NZwalks.API.Models.DTOs;

namespace NZwalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZwalksDbContext dbContext;

        public RegionsController(NZwalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var regionsDto = new List<RegionDto>();
            var regionsDomaindata = dbContext.Regions.ToList();
            foreach (var region in regionsDomaindata)
            {
                regionsDto.Add(new RegionDto()
                {
                    Id = region.Id,
                    Name = region.Name,
                    Code = region.Code
                });

            }
            return Ok(regionsDto);
        }
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetbyId(Guid id)
        {
            var Region = dbContext.Regions.FirstOrDefault(x => x.Id == id);
            return Ok(Region);
        }
        [HttpPost]
        public IActionResult PostRegion([FromBody] AddRegionDto addRegionDto)
        {
            //covert the dto into domain model 
            var regionfromreq = new Region
            {
                Code = addRegionDto.Code,
                Name = addRegionDto.Name,
                RegionImageUrl = addRegionDto.RegionImageUrl,
            };


            //use domain model to create the region  



            dbContext.Regions.Add(regionfromreq);
            dbContext.SaveChanges();
            //send the dto back to the user

            var regionDto = new Region
            {
                Id = regionfromreq.Id,
                Name = regionfromreq.Name,
                RegionImageUrl = regionfromreq.RegionImageUrl,
                Code = regionfromreq.Code
            };



            return CreatedAtAction(nameof(PostRegion), new { id = regionfromreq.Id }, regionfromreq);

        }
        [HttpPut]
        [Route("{id:Guid}")]
        public IActionResult UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionDto updateregiondto)
        {

            var foundDomainRegion = dbContext.Regions.FirstOrDefault(x => x.Id == id);
            if (foundDomainRegion == null)
            {
                return BadRequest();
            }
            foundDomainRegion.RegionImageUrl = updateregiondto.RegionImageUrl;
            foundDomainRegion.Code = updateregiondto.Code;
            foundDomainRegion.Name = updateregiondto.Name;
            dbContext.SaveChanges();

            //convert the domainmodlelto dto 
            var regiondto = new RegionDto
            {
                Id = foundDomainRegion.Id,
                Name = foundDomainRegion.Name,
                RegionImageUrl = foundDomainRegion.RegionImageUrl,
                Code = foundDomainRegion.Code
            };
            return Ok(regiondto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public IActionResult DeleteRegion([FromRoute] Guid id)
        {

            var tobedeletedregion = dbContext.Regions.FirstOrDefault(x => x.Id == id);
            if (tobedeletedregion == null)
            {
                return BadRequest();
            }
            dbContext.Regions.Remove(tobedeletedregion);
            dbContext.SaveChanges();

            var deletedregiondto = new Region
            {
                Id = tobedeletedregion.Id,
                Name = tobedeletedregion.Name,
                Code = tobedeletedregion.Code,
                RegionImageUrl = tobedeletedregion.RegionImageUrl

            };
            return Ok(deletedregiondto);
        }

    }

}

