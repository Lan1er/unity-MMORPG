using Candlelight.UI;
using Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;


public class UIChat : MonoBehaviour
{
    public HyperText textArea;
    public TabView channelTab;
    public InputField chatText;
    public Text chatTarget;
    public Dropdown channelSelect;
    void Start()
    {
        this.channelTab.OnTabSelect += OnDisplayChannelSelected;
        ChatManager.Instance.OnChat += RefreshUI;
    }

    private void OnDestroy()
    {
        ChatManager.Instance.OnChat -= RefreshUI;
    }

    void Update()
    {
        InputManager.Instance.IsInputMode = chatText.isFocused; 
    }

    void OnDisplayChannelSelected(int idx)
    {
        ChatManager.Instance.displayChannel = (ChatManager.LocalChannel)idx;
        RefreshUI();
    }

    public void RefreshUI()
    {
        this.textArea.text = ChatManager.Instance.GetCurrentMessages();
        this.channelSelect.value = (int)ChatManager.Instance.sendChannel - 1;
        if(ChatManager.Instance.SendChannel == ChatChannel.Private)
        {
            this.chatTarget.gameObject.SetActive(true);
            if (ChatManager.Instance.PrivateID != 0)
            {
                this.chatTarget.text = ChatManager.Instance.PrivateName + "";
            }
            else
                this.chatTarget.text = "<无>:";
        }
        else
        {
            this.chatTarget.gameObject.SetActive(false);
        }
    }
    public void OnClickChatLink(HyperText text,HyperText.LinkInfo link)
    {
        if(string.IsNullOrEmpty(link.Name)) 
            return;
        if(link.Name.StartsWith("c:"))
        {
            string[] strs = link.Name.Split(":".ToCharArray());
            UIPopCharMenu menu = UIManager.Instance.Show<UIPopCharMenu>();
            menu.targetId = int.Parse(strs[1]);
            menu.targetName = strs[2];
        }          
    }
    public void OnClickSend()
    {
        Debug.Log("点击发送按钮，输入框原始内容：[" + this.chatText.text + "]");
        OnEndInput(this.chatText.text);
    }
    public void OnEndInput(string text)
    {
        Debug.Log("触发OnEndInput，输入内容：[" + text + "]，是否空白：" + string.IsNullOrEmpty(text));
        if (!string.IsNullOrEmpty(text.Trim())) 
            this.SendChat(text);
        this.chatText.text = "";
    }
    void SendChat(string content)
    {
        ChatManager.Instance.SendChat(content, ChatManager.Instance.PrivateID, ChatManager.Instance.PrivateName);
    }
    public void OnSendChannelChanged(int idx)
    {
        if(ChatManager.Instance.sendChannel == (ChatManager.LocalChannel)(idx +1))
            return;
        if(!ChatManager.Instance.SetSendChannel((ChatManager.LocalChannel)idx +1))
        {
            this.channelSelect.value = (int)ChatManager.Instance.sendChannel - 1;
        }
        else
        {
            this.RefreshUI();
        }
    }
}

