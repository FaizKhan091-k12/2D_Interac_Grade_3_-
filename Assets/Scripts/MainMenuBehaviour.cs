using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;

public class MainMenuBehaviour : MonoBehaviour
{
   [SerializeField] private Transform tittle;
   [SerializeField] private Transform blue_btn, orange_Btn;
   [Header("Level 1")] [SerializeField] private Transform level_One;

   [SerializeField] private Transform one_topPanel;
   [SerializeField] private Transform[] one_Btns;
   [SerializeField] private Transform sterIcon, backBtn;

   private void Start()
   {
      InitializeMenu();
   }

   void InitializeMenu()
   {
      level_One.localScale = Vector3.zero;
      tittle.localScale = Vector3.zero;
      blue_btn.localScale = Vector3.zero;
      orange_Btn.localScale = Vector3.zero;
      one_topPanel.localScale = Vector3.zero;
      sterIcon.localScale = Vector3.zero;
      backBtn.localScale = Vector3.zero;
      backBtn.GetComponent<UIHoverClickEffect>().enableIdlePulse = false;
      foreach (var btns in one_Btns)
      {
         btns.localScale = Vector3.zero;
         btns.GetComponent<UIHoverClickEffect>().enabled = false;
      }

      tittle.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack).OnComplete(() =>
         blue_btn.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack)
            .OnComplete(() =>
               orange_Btn.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack).OnComplete(() => ButtonsAnim())));
      ;
   }

   void ButtonsAnim()
   {
      blue_btn.GetComponent<UIHoverClickEffect>().enableIdlePulse = true;
      orange_Btn.GetComponent<UIHoverClickEffect>().enableIdlePulse = true;
   }

   public void ClickBlueButton()
   {
      blue_btn.GetComponent<UIHoverClickEffect>().enabled = false;
      orange_Btn.GetComponent<UIHoverClickEffect>().enabled = false;
      orange_Btn.DOScale(Vector3.zero, .2f).SetEase(Ease.InBack).OnComplete(() =>
         blue_btn.DOScale(Vector3.zero, .2f).SetEase(Ease.InBack)
            .OnComplete(() =>
               tittle.DOScale(Vector3.zero, .2f).SetEase(Ease.InBack)
                  .OnComplete(() => level_One.localScale = Vector3.one).OnComplete(() => InitializeLevelOne())));
   }

   // Level One Settings

   void InitializeLevelOne()
   {
      level_One.localScale = Vector3.one;
      one_topPanel.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack).OnComplete(() => LevelOneBtns());
   }

   void LevelOneBtns()
   {
      StartCoroutine(OneBtns());
   }

   IEnumerator OneBtns()
   {
      for (int i = 0; i < one_Btns.Length; i++)
      {
         one_Btns[i].DOScale(Vector3.one, .1f).SetEase(Ease.OutBack);
         yield return new WaitForSeconds(.1f);
      }

      foreach (var btns in one_Btns)
      {
         btns.GetComponent<UIHoverClickEffect>().enabled = true;
      }

      sterIcon.DOScale(Vector3.one, .2f).SetEase(Ease.OutBack);
      backBtn.DOScale(Vector3.one, .2f).SetEase(Ease.OutBack);
      backBtn.GetComponent<UIHoverClickEffect>().enableIdlePulse = true;
   }



}
