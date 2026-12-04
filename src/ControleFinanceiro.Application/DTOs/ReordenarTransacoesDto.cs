namespace ControleFinanceiro.Application.DTOs;

public class ReordenarTransacoesDto
{
    public List<ItemReordenacaoDto> Itens { get; set; } = [];
}

public class ItemReordenacaoDto
{
    public int TransacaoId { get; set; }
    public int Ordem { get; set; }
    public DateTime? DataCompensacao { get; set; }
}