using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GenerateBackground : MonoBehaviour
{
    [SerializeField]
    Material anyMaterial;
    [SerializeField]
    float outlineSize;
    [SerializeField]
    Color color;
    // Start is called before the first frame update
    void Start()
    {
        if (transform.parent.name == "Background")
        {
            //var up = Instantiate(this.gameObject, transform.position + new Vector3(outlineSize / 100, outlineSize / 100, 0), Quaternion.identity, transform);
            //var down = Instantiate(up.gameObject, transform.position + new Vector3(-outlineSize / 100, outlineSize / 100, 0), Quaternion.identity, transform);
            //var left = Instantiate(up.gameObject, transform.position + new Vector3(outlineSize / 100, -outlineSize / 100, 0), Quaternion.identity, transform);
            //var right = Instantiate(up.gameObject, transform.position + new Vector3(-outlineSize / 100, -outlineSize / 100, 0), Quaternion.identity, transform);
            var up = Instantiate(this.gameObject, transform.position + new Vector3(outlineSize / 100, 0, 0), Quaternion.identity, transform);
            var down = Instantiate(up.gameObject, transform.position + new Vector3(-outlineSize / 100, 0, 0), Quaternion.identity, transform);
            var left = Instantiate(up.gameObject, transform.position + new Vector3(0, outlineSize / 100, 0), Quaternion.identity, transform);
            var right = Instantiate(up.gameObject, transform.position + new Vector3(0, -outlineSize / 100, 0), Quaternion.identity, transform);
            up.GetComponent<TilemapRenderer>().material = anyMaterial;
            down.GetComponent<TilemapRenderer>().material = anyMaterial;
            left.GetComponent<TilemapRenderer>().material = anyMaterial;
            right.GetComponent<TilemapRenderer>().material = anyMaterial;
            up.GetComponent<TilemapRenderer>().sortingOrder = -4;
            down.GetComponent<TilemapRenderer>().sortingOrder = -4;
            left.GetComponent<TilemapRenderer>().sortingOrder = -4;
            right.GetComponent<TilemapRenderer>().sortingOrder = -4;
            up.GetComponent<Tilemap>().color = color;
            down.GetComponent<Tilemap>().color = color;
            left.GetComponent<Tilemap>().color = color;
            right.GetComponent<Tilemap>().color = color;

        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
