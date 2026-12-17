using UnityEngine;

public class TargetVisuals : MonoBehaviour
{   
    [Header("References")]

    [Header("Normal")]
    [SerializeField] private SpriteRenderer _bodySprite;
    [SerializeField] private SpriteRenderer _faceSprite;
    [SerializeField] private SpriteRenderer _hatSprite;
    [Header("Normal")]
    [SerializeField] private SpriteRenderer _bodySpriteHit;
    [SerializeField] private SpriteRenderer _faceSpriteHit;
    [SerializeField] private SpriteRenderer _hatSpriteHit;

    [Header("Child Random Sprites")]
    [SerializeField] private Sprite[] _randomBodies;
    [SerializeField] private Sprite[] _randomHat;
    [SerializeField] private Sprite[] _randomFace;
    [SerializeField] private Sprite[] _randomFaceHit;

    [ContextMenu("Randomize")]
    public void GenerateChild()
    {
        int randomBody = Random.Range(0, _randomBodies.Length);
        int randomFace = Random.Range(0, _randomFace.Length);
        int randomHat = Random.Range(0, _randomHat.Length);

        _bodySprite.sprite = _randomBodies[randomBody];
        _bodySpriteHit.sprite = _randomBodies[randomBody];

        _hatSprite.sprite = _randomHat[randomHat];
        _hatSpriteHit.sprite = _randomHat[randomHat];

        _faceSprite.sprite = _randomFace[randomFace];
        _faceSpriteHit.sprite = _randomFaceHit[randomFace];
    }
    
}

