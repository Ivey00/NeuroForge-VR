using System;
using System.Text.RegularExpressions;
using NeuroForge.Laboratory.EDA;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NeuroForge.Laboratory
{
    public enum FeedbackTone { Instruction,Success,Error }
    public enum FeedbackRole { Instruction,Welcome,Import,CleaningProgress,CleaningInstruction,CleaningBadge,CleaningSummary,Statistics,Distribution,Relationships,Split,Training,Evaluation }
    [DefaultExecutionOrder(500)]
    public sealed class FeedbackPanel : MonoBehaviour
    {
        public TMP_Text source,display;
        public Image background;
        public Canvas surface;
        public Component owner;
        public FeedbackRole role;
        public int mission;
        public float fontSize=40,baseHeight=100,padding=12;
        public Color instructionColor=new Color(165/255f,223/255f,245/255f);
        public Color successColor=new Color(22/255f,134/255f,84/255f);
        public Color errorColor=new Color(200/255f,63/255f,79/255f);
        public bool artworkVisible;
        [NonSerialized] public string instructionOverride;
        public FeedbackTone CurrentTone {get;private set;}
        float until;
        string temporary;
        FeedbackTone temporaryTone;
        int previousStage=-1;
        string measuredText;
        float measuredWidth=-1,measuredFont=-1,measuredPadding=-1,preferredHeight;
        static readonly Regex ColorTags=new Regex("</?color[^>]*>",RegexOptions.IgnoreCase);
        public static void Notify(TMP_Text label,string message,FeedbackTone tone,float seconds=3.5f)
        {if(label){var p=label.GetComponent<FeedbackPanel>();if(p)p.Pulse(message,tone,seconds);}}
        public void Pulse(string message,FeedbackTone tone,float seconds=3.5f)
        {temporary=message;temporaryTone=tone;until=Time.unscaledTime+seconds;}
        void LateUpdate(){RenderAt(Time.unscaledTime);}
        public FeedbackTone ResolveTone()
        {
            string text=source?source.text:"";
            switch(role)
            {
                case FeedbackRole.Welcome:return owner is WelcomeExperience w && w.WelcomeCompleted?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.Import:return owner is DataImportExperience i && i.state && i.state.Imported?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.CleaningProgress:case FeedbackRole.CleaningSummary:return owner is CleaningExperience c && c.Practice!=null && c.Practice.Complete?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.CleaningInstruction:case FeedbackRole.CleaningBadge:return owner is CleaningExperience clean && clean.Practice!=null && clean.Practice.Stage>mission?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.Statistics:
                    if(owner is EDAStatisticsStation stats && stats.experience && stats.experience.Blocker!=null)return FeedbackTone.Error;
                    if(text=="Choose Study Hours or Absences")return FeedbackTone.Error;
                    return text.Contains("analyzed")?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.Distribution:return text.Contains("/ 3 explored")?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.Relationships:return text.StartsWith("EDA complete",StringComparison.OrdinalIgnoreCase)?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.Split:
                    if(text.StartsWith("That box is full") || text.StartsWith("Row returned safely") || text.StartsWith("Place every row") || text.Contains("needs attention"))return FeedbackTone.Error;
                    return owner is DataSplitExperience split && (split.Completed || split.assignment!=null && split.assignment.Valid)?FeedbackTone.Success:FeedbackTone.Instruction;
                case FeedbackRole.Training:
                    if(owner is ModelTrainingExperience train){if(train.Ready && train.Blocker!=null)return FeedbackTone.Error;if(train.Learned)return FeedbackTone.Success;}
                    return text.IndexOf("diverged",StringComparison.OrdinalIgnoreCase)>=0 || text.IndexOf("non-finite",StringComparison.OrdinalIgnoreCase)>=0?FeedbackTone.Error:FeedbackTone.Instruction;
                case FeedbackRole.Evaluation:
                    if(owner is ModelEvaluationExperience e && e.state && e.state.EvaluationComplete)return FeedbackTone.Success;
                    return text.Contains("invalid") || text.Contains("incompatible") || text.Contains("must stay separate") || text.Contains("repeated record")?FeedbackTone.Error:FeedbackTone.Instruction;
                default:return FeedbackTone.Instruction;
            }
        }
        public void RenderAt(float now)
        {
            if(!source || !display || !background || !surface)return;
            // Observe actual mission progression: filling a socket alone is not success.
            if(role==FeedbackRole.CleaningProgress && owner is CleaningExperience clean && clean.Ready)
            {
                int stage=clean.Practice.Stage;
                if(previousStage>=0 && stage>previousStage)
                {
                    string[] messages={"","Missing values handled!","Number format fixed!","Duplicates removed!","Data cleaning complete!"};
                    temporary=messages[Mathf.Clamp(stage,0,4)];temporaryTone=FeedbackTone.Success;until=now+4;
                }
                previousStage=stage;
            }
            string instruction=instructionOverride??source.text;
            surface.enabled=!artworkVisible && !string.IsNullOrWhiteSpace(instruction);
            surface.gameObject.SetActive(surface.enabled);
            if(!surface.enabled)return;
            CurrentTone=temporary!=null && now<until?temporaryTone:ResolveTone();
            display.text=ColorTags.Replace(temporary!=null && now<until?temporary:instruction,"");
            display.fontSize=Mathf.Max(40,fontSize);display.enableAutoSizing=false;display.fontStyle=FontStyles.Bold;
            display.color=CurrentTone==FeedbackTone.Instruction?Color.black:Color.white;
            background.color=CurrentTone==FeedbackTone.Success?successColor:CurrentTone==FeedbackTone.Error?errorColor:instructionColor;
            var rect=surface.GetComponent<RectTransform>();float width=rect.sizeDelta.x;
            if(measuredText!=display.text || measuredWidth!=width || measuredFont!=display.fontSize || measuredPadding!=padding)
            {preferredHeight=display.GetPreferredValues(display.text,Mathf.Max(80,width-padding*2),Mathf.Infinity).y+padding*2;measuredText=display.text;measuredWidth=width;measuredFont=display.fontSize;measuredPadding=padding;}
            float height=Mathf.Max(baseHeight,preferredHeight);
            rect.sizeDelta=new Vector2(width,height);display.margin=new Vector4(padding,padding,padding,padding);
        }
    }
}
