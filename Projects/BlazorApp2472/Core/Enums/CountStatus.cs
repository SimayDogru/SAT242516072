using Attributes;

namespace Enums;

public enum CountStatus
 
{
 
    [Color("secondary"), Symbol("○"), DisplayText("Sayım bekliyor")]
    NotCounted = 0,

    [Color("success"), Symbol("✓"), DisplayText("Sayım tamam")]
    Counted = 1,

    [Color("danger"), Symbol("!"), DisplayText("Fark var")]
    Discrepancy = 2
 
}
