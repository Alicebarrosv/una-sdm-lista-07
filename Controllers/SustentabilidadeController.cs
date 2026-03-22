using Microsoft.AspNetCore.Mvc;
namespace EcoTrackApi.Controllers;


[ApiController]
[Route ("[Controller]")]

public class SustentabilidadeController : ControllerBase
{
    private static readonly string[] Dicas = new[]
    {
        "Troque lâmpadas incandescentes por LED: economiza 80% de energia",
        "Desligue aparelhos da tomada quando não estiver usando: evita desperdício de energia fantasma.",
        "Reutilize água da chuva para regar plantas e limpar áreas externas.",
        "Opte por produtos locais e sazonais: reduzem transporte e emissões de carbono.",
        "Separe corretamente o lixo reciclável e orgânico para facilitar a coleta seletiva.",
        "Leve sua própria sacola reutilizável ao mercado e evite sacolas plásticas.",
        "Doe roupas e objetos em bom estado em vez de descartá-los.",
        "Plante árvores: ajudam a absorver CO2 e melhorar a qualidade do ar.",
        "Use garrafas reutilizáveis em vez de comprar água em garrafas plásticas.",
        "Aproveite a luz natural e reduza o uso de lâmpadas durante o dia.",
        "Prefira eletrodomésticos com selo de eficiência energética."
    };
    [HttpGet]
    public string Get()
    {
        var random = new Random();
        return Dicas[random.Next(Dicas.Length)];
    }
    
        
    
}