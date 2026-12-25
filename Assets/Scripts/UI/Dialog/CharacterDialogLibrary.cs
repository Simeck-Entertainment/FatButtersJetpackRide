using Steamworks;
using UnityEngine;

[CreateAssetMenu(fileName ="NewDialogNoiseLib", menuName ="Fatbutters/Character Dialog Noise Library")] //
public class CharacterDialogLibrary : ScriptableObject
{
[SerializeField] public string CharacterName;
[SerializeField] public Sprite portrait;
[SerializeField] public AudioClip A;
[SerializeField] public AudioClip B;
[SerializeField] public AudioClip C;
[SerializeField] public AudioClip D;
[SerializeField] public AudioClip E;
[SerializeField] public AudioClip F;
[SerializeField] public AudioClip G;
[SerializeField] public AudioClip H;
[SerializeField] public AudioClip I;
[SerializeField] public AudioClip J;
[SerializeField] public AudioClip K;
[SerializeField] public AudioClip L;
[SerializeField] public AudioClip M;
[SerializeField] public AudioClip N;
[SerializeField] public AudioClip O;
[SerializeField] public AudioClip P;
[SerializeField] public AudioClip Q;
[SerializeField] public AudioClip R;
[SerializeField] public AudioClip S;
[SerializeField] public AudioClip T;
[SerializeField] public AudioClip U;
[SerializeField] public AudioClip V;
[SerializeField] public AudioClip W;
[SerializeField] public AudioClip X;
[SerializeField] public AudioClip Y;
[SerializeField] public AudioClip Z;
[SerializeField] public AudioClip ONE;
[SerializeField] public AudioClip TWO;
[SerializeField] public AudioClip THREE;
[SerializeField] public AudioClip FOUR;
[SerializeField] public AudioClip FIVE;
[SerializeField] public AudioClip SIX;
[SerializeField] public AudioClip SEVEN;
[SerializeField] public AudioClip EIGHT;
[SerializeField] public AudioClip NINE;
[SerializeField] public AudioClip ZERO;
[SerializeField] public AudioClip AMPERSAND;

    public AudioClip GetClip(char c)
    {
        return char.ToUpperInvariant(c) switch
        {
            'A' => A, 'B' => B, 'C' => C, 'D' => D, 'E' => E, 'F' => F,
            'G' => G, 'H' => H, 'I' => I, 'J' => J, 'K' => K, 'L' => L,
            'M' => M, 'N' => N, 'O' => O, 'P' => P, 'Q' => Q, 'R' => R,
            'S' => S, 'T' => T, 'U' => U, 'V' => V, 'W' => W, 'X' => X,
            'Y' => Y, 'Z' => Z,
            '1' => ONE, '2' => TWO, '3' => THREE, '4' => FOUR, '5' => FIVE,
            '6' => SIX, '7' => SEVEN, '8' => EIGHT, '9' => NINE, '0' => ZERO,
            '&' => AMPERSAND,
            _ => null   // spaces, punctuation, anything else
        };
    }
}
