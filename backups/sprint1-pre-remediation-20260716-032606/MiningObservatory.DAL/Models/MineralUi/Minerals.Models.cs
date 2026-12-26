

namespace MiningObservatory.DAL.Models.MineralUi
{
    public class MineralsUiDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string MineralsImage { get; set; }

        public List<MineralsProprtyUiDto> Properties { get; set; }
        public List<MineralsIndustriesUiDto> Industries { get; set; }
    }
    public class MineralsIndustriesUiDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string industryImage { get; set; }
    }
    public class MineralsProprtyUiDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
