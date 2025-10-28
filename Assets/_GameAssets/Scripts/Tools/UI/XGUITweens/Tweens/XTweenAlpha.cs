using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XTweenAlpha : XTweener 
{
	[HideInInspector]
	public float from = 1;
	[HideInInspector]
	public float startAlpha = 0;
	[HideInInspector]
	public float to = 0;
	[HideInInspector]
	public float endAlpha = 0;
	[HideInInspector]
	public bool includeChildren = true;
	
	[HideInInspector]
	public string type;
	
	[HideInInspector]
	public float value;

	/// <summary>
	/// Sets the value that will be changed, when the from hasn't been set it will change to the starting value
	/// </summary>
	
	public override void SetValue()
	{
		if (this.GetComponent<Image>() != null) 		{ value = this.GetComponent<Image>().color.a; 	type = "Image"; }
		else if (this.GetComponent<RawImage>() != null) { value = this.GetComponent<RawImage>().color.a;  type = "RawImage"; }
		else if (this.GetComponent<Text>() != null) 	{ value = this.GetComponent<Text>().color.a;  	type = "Text"; }
		else if (this.GetComponent<TextMeshProUGUI>() != null) 	{ value = this.GetComponent<TextMeshProUGUI>().color.a;  	type = "TextMeshProUGUI"; }
		else value = 1;

		startAlpha = from;
		endAlpha = to;
	}

	/// <summary>
	/// Changes value every frame
	/// </summary>
	
	public override void ChangeValue(float factor)
	{
		value = Mathf.Lerp(startAlpha, endAlpha, factor);

		ObjectType();
	}

	/// <summary>
	/// Changes the real value
	/// </summary>
	
	public override void ObjectType()
	{
		Color tempColor = Color.white;
		switch(type)
		{
		case "Text":
			tempColor = this.GetComponent<Text>().color;
			tempColor.a = value;
			this.GetComponent<Text>().color = tempColor;
			break;
		case "Image":
			tempColor = this.GetComponent<Image>().color;
			tempColor.a = value;
			this.GetComponent<Image>().color = tempColor;
			break;
		case "RawImage":
			tempColor = this.GetComponent<RawImage>().color;
			tempColor.a = value;
			this.GetComponent<RawImage>().color = tempColor;
			break;
			case "TextMeshProUGUI":
				tempColor = this.GetComponent<TextMeshProUGUI>().color;
				tempColor.a = value;
				this.GetComponent<TextMeshProUGUI>().color = tempColor;
				break;
		}
		if (includeChildren)
		{
			foreach(Image img in this.GetComponentsInChildren<Image>())	
			{
				tempColor = img.color;
				tempColor.a = value;
				img.color = tempColor;
			}
			foreach(RawImage rimg in this.GetComponentsInChildren<RawImage>()) 
			{
				tempColor = rimg.color;
				tempColor.a = value;
				rimg.color = tempColor;
			}
			foreach(Text txt in this.GetComponentsInChildren<Text>()) 
			{
				tempColor = txt.color;
				tempColor.a = value;
				txt.color = tempColor;
			}
			foreach (TextMeshProUGUI txt in this.GetComponentsInChildren<TextMeshProUGUI>()) {
				tempColor = txt.color;
				tempColor.a = value;
				txt.color = tempColor;
			}
		}
	}

	/// <summary>
	/// Sets starting value to current value
	/// </summary>
	
	public override void SetStartValue()
	{
		startAlpha = value;
		endAlpha = to;
	}

	/// <summary>
	/// Sets end value to current value
	/// </summary>
	
	public override void SetEndValue()
	{
		startAlpha = from;
		endAlpha = value;
	}
}
