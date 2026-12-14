using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardMove : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public static Vector2 DefaultPos;

    void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
    {
        //DefaultPos = this.transform.position;
        //DefaultPos = new Vector3(50,1000,0);
    }

    void IDragHandler.OnDrag(PointerEventData eventData)
    {
        AudioSource card = GetComponent<AudioSource>();
        if (card.GetComponent<AudioSource>().isPlaying) return;
        else card.Play();

        Vector2 currentPos = eventData.position;
        this.transform.position = currentPos;

    }

    void IEndDragHandler.OnEndDrag(PointerEventData eventData)
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //this.transform.position = DefaultPos;

    }
}