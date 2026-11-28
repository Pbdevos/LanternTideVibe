public class InteriorExit : Interactable {
    void Start() {
        prompt = "Go outside";
    }

    public override void Interact() {
        SceneTransition.ExitToIsland();
    }
}
