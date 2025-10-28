using UnityEngine;
using UnityEngine.UI;

public class XTweenPositionTransform : XTweener {
    public Vector3 from = new Vector3(0, 0, 0);
    public Vector3 startPosition = new Vector3(0, 0, 0);
    public Vector3 to = new Vector3(0, 0, 0);
    public Vector3 endPosition = new Vector3(0, 0, 0);
    public bool relativeToObject = false;
    public bool isLocal = false;

    public bool checkX = true;
    public bool checkY = true;
    public bool checkZ = true;

    [HideInInspector]
    public string type;

    [HideInInspector]
    public Vector3 value;

    /// <summary>
    /// Sets the value that will be changed, when the from hasn't been set it will change to the starting value
    /// </summary>

    public override void SetValue() {
        value = this.GetComponent<Transform>().position;

        startPosition = new Vector3(checkX ? from.x : this.transform.position.x, checkY ? from.y : this.transform.position.y, checkZ ? from.z : this.transform.position.z);
        endPosition = new Vector3(checkX ? to.x : this.transform.position.x, checkY ? to.y : this.transform.position.y, checkZ ? to.z : this.transform.position.z);
        if (relativeToObject) {
            startPosition = new Vector3(checkX ? from.x : this.transform.localPosition.x, checkY ? from.y : this.transform.localPosition.y, checkZ ? from.z : this.transform.localPosition.z) + value;
            endPosition = new Vector3(checkX ? to.x : this.transform.localPosition.x, checkY ? to.y : this.transform.localPosition.y, checkZ ? to.z : this.transform.localPosition.z) + value;
        }
    }

    /// <summary>
    /// Changes value every frame
    /// </summary>

    public override void ChangeValue(float factor) {
        value = Vector3.Lerp(startPosition, endPosition, factor);
        ObjectType();
    }

    /// <summary>
    /// Changes the real value
    /// </summary>

    public override void ObjectType() {
        Vector3 tempMovement = isLocal ? transform.localPosition : transform.position; // (DG) why set the variable to this?
        tempMovement = new Vector3(
            checkX ? value.x : isLocal ? this.transform.localPosition.x: this.transform.localPosition.x,
            checkY ? value.y : isLocal ? this.transform.localPosition.y: this.transform.localPosition.y,
            checkZ ? value.z : isLocal ? this.transform.localPosition.z: this.transform.localPosition.z);
        if (isLocal) {
            this.GetComponent<Transform>().localPosition = tempMovement;
        } else {
            this.GetComponent<Transform>().position = tempMovement;
        }
    }

    /// <summary>
    /// Sets starting value to current value
    /// </summary>

    public override void SetStartValue() {
        if (isLocal) {
            startPosition = new Vector3(checkX ? value.x : this.transform.localPosition.x, checkY ? value.y : this.transform.localPosition.y, checkZ ? value.z : this.transform.localPosition.z);
            endPosition = new Vector3(checkX ? to.x : this.transform.localPosition.x, checkY ? to.y : this.transform.localPosition.y, checkZ ? to.z : this.transform.localPosition.z);
        } else {
            startPosition = new Vector3(checkX ? value.x : this.transform.position.x, checkY ? value.y : this.transform.position.y, checkZ ? value.z : this.transform.position.z);
            endPosition = new Vector3(checkX ? to.x : this.transform.position.x, checkY ? to.y : this.transform.position.y, checkZ ? to.z : this.transform.position.z);
        }

    }

    /// <summary>
    /// Sets end value to current value
    /// </summary>

    public override void SetEndValue() {
        if (isLocal) {
            startPosition = new Vector3(checkX ? from.x : this.transform.localPosition.x, checkY ? from.y : this.transform.localPosition.y, checkZ ? from.z : this.transform.localPosition.z);
            endPosition = new Vector3(checkX ? value.x : this.transform.localPosition.x, checkY ? value.y : this.transform.localPosition.y, checkZ ? value.z : this.transform.localPosition.z);
        } else {
            startPosition = new Vector3(checkX ? from.x : this.transform.position.x, checkY ? from.y : this.transform.position.y, checkZ ? from.z : this.transform.position.z);
            endPosition = new Vector3(checkX ? value.x : this.transform.position.x, checkY ? value.y : this.transform.position.y, checkZ ? value.z : this.transform.position.z);
        }

    }
}
