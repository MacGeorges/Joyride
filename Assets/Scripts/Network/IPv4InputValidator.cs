using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "TextMeshPro/Input Validators/IPv4")]
public class IPv4InputValidator : TMP_InputValidator
{
    // Accepts every partial step of "0.0.0.0": "1", "1.", "1.2", ..., "255.255.255.255"
    private static readonly Regex partialIp = new Regex(@"^[0-9]{1,3}(\.[0-9]{1,3}){0,2}(\.[0-9]{0,3})?$");

    public override char Validate(ref string text, ref int pos, char ch)
    {
        string candidate = text.Insert(pos, ch.ToString());
        if (!partialIp.IsMatch(candidate))
            return '\0';

        text = candidate;
        pos++;
        return ch;
    }
}