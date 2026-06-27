using Models;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIQuestDialog : UIWindow 
{
	public UIQuestInfo questInfo;

	public Quest quest;

	public GameObject openButtons;
	public GameObject submitButtons;

	void Start () {
		
	}
	
	public void SetQuest(Quest quest)
	{
		this.quest = quest;
		this.UpdateQuest();
		if(this.quest.Info == null)
		{
			openButtons.SetActive(true);
            submitButtons.SetActive(false);
		}
		else
		{
			if(this.quest.Info.Status == SkillBridge.Message.QuestStatus.Complated)
			{
                openButtons.SetActive(true);
                submitButtons.SetActive(false);
            }
			else
			{
                openButtons.SetActive(false);
                submitButtons.SetActive(false);
            }
		}
	}

    void UpdateQuest()
    {
        if(this.questInfo != null)
		{
			if(this.quest != null)
			{
				this.questInfo.SetQuestInfo(quest);	
			}
		}
    }
}
