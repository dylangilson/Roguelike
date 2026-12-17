using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour, Interactable, ISavable {
    [SerializeField] ItemBase item;

    public bool Used { get; set; } = false;

    public IEnumerator Interact(Transform initiator) {
        if (!Used) {
            initiator.GetComponent<Bag>().AddItem(item);
        
            Used = true;
            
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<BoxCollider2D>().enabled = false;

            string playerName = initiator.GetComponent<PlayerController>().PlayerName;

            AudioManager.i.PlaySfx(AudioID.ITEM_OBTAINED, pauseMusic: true);
        
            yield return DialogueManager.Instance.ShowDialogueText($"{playerName} found {item.ItemName}!");
        }
    }

    public object CaptureState() {
        return Used;
    }

    public void RestoreState(object state) {
        Used = (bool)state;

        if (Used) {
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
