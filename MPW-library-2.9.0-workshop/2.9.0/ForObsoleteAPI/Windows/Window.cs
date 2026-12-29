using System;
using System.Reflection;

using TMPro;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MPW
{
	public class Window : MonoBehaviour
	{
		public string Name
		{
			get => _WindowType.GetPropertyValue<string>("Name", Behaviour);
			set => _WindowType.SetPropertyValue("Name", Behaviour, value);
		}

		public Sprite Icon
		{
			get => _WindowType.GetPropertyValue<Sprite>("Icon", Behaviour);
			set => _WindowType.SetPropertyValue("Icon", Behaviour, value);
		}
		
		public TextMeshProUGUI TitleTMP;
		public Image IconImage;

		public RectTransform TopRightButtonsGroupRectTransform;

		public RectTransform Viewport;

		public UnityEvent OnClose = new UnityEvent();

		public sbyte CurrentCloseProtection;
		
		public MonoBehaviour Behaviour;
		
		protected Type _WindowType;

		public virtual void Initialize(MonoBehaviour window)
		{
			Behaviour = window;
			_WindowType = window.GetType();

			TitleTMP = _WindowType.GetPropertyValue<TextMeshProUGUI>("NameTmp", Behaviour);
			IconImage = _WindowType.GetPropertyValue<Image>("IconImage", Behaviour);
			TopRightButtonsGroupRectTransform = _WindowType.GetPropertyValue<RectTransform>("DraggablePanelButtonsContainer", Behaviour);

			Viewport = _WindowType.GetPropertyValue<RectTransform>("Viewport", Behaviour);

			Debug.Log("Add close event listener...");
			ObsoleteAPIBridge.InvokeStaticMethod("WindowManagerBehaviour", "AddCloseEventListener", new Type[2]
			{
				typeof(MonoBehaviour),
				typeof(Action),
			}, Behaviour, (Action)CloseEventHandler);
		}

		public void SetSize(Vector2 size) => _WindowType.SetPropertyValue("Size", Behaviour, size);
		public virtual void Close() => _WindowType.InvokeMethod("Close", Behaviour);

		private void CloseEventHandler()
		{
			try
			{
				OnClose.Invoke();
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to invoke {nameof(OnClose)} event: {ex}");
			}
		}
	}
}
