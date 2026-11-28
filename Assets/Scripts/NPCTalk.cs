public class NPCTalk : Interactable {
    public string npcId;
    public string npcName;

    void Start() {
        prompt = "Talk to " + npcName;
    }

    public override void Interact() {
        DialogueUI.Open(Dialogues.RootFor(npcId));
    }
}
