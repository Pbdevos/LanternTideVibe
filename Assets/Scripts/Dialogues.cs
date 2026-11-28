using System.Collections.Generic;

public class DialogueNode {
    public string speaker;
    public string text;
    public List<DialogueOption> options = new List<DialogueOption>();

    public DialogueNode(string speaker, string text) {
        this.speaker = speaker;
        this.text = text;
    }
}

public class DialogueOption {
    public string label;
    public DialogueNode next;

    public DialogueOption(string label, DialogueNode next) {
        this.label = label;
        this.next = next;
    }
}

public static class Dialogues {
    public static DialogueNode RootFor(string id) {
        switch (id) {
            case "mira": return Mira();
            case "tom": return Tom();
            case "pippin": return Pippin();
            case "sage": return Sage();
            case "owner": return Owner(GameState.HouseName);
            default: return Generic(id);
        }
    }

    static DialogueNode Mira() {
        var root = new DialogueNode("Mira", "Oh! A visitor! You must be the lantern keeper, yes?");
        var who = new DialogueNode("Mira", "I'm Mira - I bake bread for the whole island. Though lately we bake by lantern light. The ovens stay warm up here in the clouds!");
        var island = new DialogueNode("Mira", "This island? It lifted off the sea one stormy night and carried all of us up into the sky. Nobody minds - the view is lovely and the bread rises faster.");
        var lan = new DialogueNode("Mira", "Lanterns keep the island aloft, you know. Collect all twelve and the island will glow like a little star. I've seen three drift off past the waterfall!");
        Wire(who, root, island);
        Wire(island, root, lan);
        Wire(lan, root);
        root.options.Add(new DialogueOption("Who are you?", who));
        root.options.Add(new DialogueOption("Tell me about this island.", island));
        root.options.Add(new DialogueOption("Do you know about lanterns?", lan));
        root.options.Add(new DialogueOption("Goodbye.", null));
        return root;
    }

    static DialogueNode Tom() {
        var root = new DialogueNode("Old Tom", "Ho there, keeper. Mind the waterfall - it's a long way down.");
        var fish = new DialogueNode("Old Tom", "I used to fish the sea below. Now I fish the clouds. Yesterday I caught a rainbow. It was delicious.");
        var fall = new DialogueNode("Old Tom", "The waterfall pours off the edge of the island into nothing. Sometimes lanterns float down with it. Shame, really - they never come back up.");
        var sage = new DialogueNode("Old Tom", "Go see Elder Sage by the plaza. She remembers when the island was still on the ground.");
        Wire(fish, root, fall);
        Wire(fall, root, sage);
        Wire(sage, root);
        root.options.Add(new DialogueOption("What do you do here?", fish));
        root.options.Add(new DialogueOption("What's down the waterfall?", fall));
        root.options.Add(new DialogueOption("Who is Elder Sage?", sage));
        root.options.Add(new DialogueOption("Goodbye.", null));
        return root;
    }

    static DialogueNode Pippin() {
        var root = new DialogueNode("Pippin", "Hi hi hi! Are you going to race me to the lanterns? I'm the fastest on the island!");
        var race = new DialogueNode("Pippin", "Okay okay, race you to the big lamppost in the middle! On three! ...You're not moving! Haha, I win by default!");
        var game = new DialogueNode("Pippin", "The best game is chasing lanterns when they drift off. They wobble like little ghosts. Do you like ghosts? I like ghosts a little.");
        Wire(race, root, game);
        Wire(game, root);
        root.options.Add(new DialogueOption("Race you!", race));
        root.options.Add(new DialogueOption("What games do you play?", game));
        root.options.Add(new DialogueOption("Bye bye!", null));
        return root;
    }

    static DialogueNode Sage() {
        var root = new DialogueNode("Elder Sage", "Ah. The lantern keeper. The island has been waiting for you.");
        var lore = new DialogueNode("Elder Sage", "Long ago this island sat on the seabed. On the night of the great storm it rose into the sky to keep its lanterns burning - twelve flames, one for each house of the village.");
        var why = new DialogueNode("Elder Sage", "A lantern is a small sun. When all twelve glow together, the island remembers the dawn and shines for everyone below. So go - collect them, child.");
        var tip = new DialogueNode("Elder Sage", "Look behind the houses, along the streets, and near the waterfall. And mind the cutaway walls - the fronts are open so the light can get in.");
        Wire(lore, root, why);
        Wire(why, root, tip);
        Wire(tip, root);
        root.options.Add(new DialogueOption("Why lanterns?", why));
        root.options.Add(new DialogueOption("Tell me the island's story.", lore));
        root.options.Add(new DialogueOption("Any advice?", tip));
        root.options.Add(new DialogueOption("Farewell.", null));
        return root;
    }

    static DialogueNode Owner(string houseName) {
        if (string.IsNullOrEmpty(houseName)) houseName = "my home";
        var root = new DialogueNode("Homeowner", "Welcome to " + houseName + "! Make yourself at home.");
        var cut = new DialogueNode("Homeowner", "Yes, we leave the front wall off - a cutaway, like a dollhouse. The sun comes right in, and so can you.");
        var lan = new DialogueNode("Homeowner", "If you're hunting lanterns, they like the quiet corners. We keep one burning here every night.");
        Wire(cut, root, lan);
        Wire(lan, root);
        root.options.Add(new DialogueOption("Why no front wall?", cut));
        root.options.Add(new DialogueOption("Do you have lanterns here?", lan));
        root.options.Add(new DialogueOption("It's lovely in here.", null));
        return root;
    }

    static DialogueNode Generic(string id) {
        var root = new DialogueNode(id, "Hello, traveler!");
        root.options.Add(new DialogueOption("Goodbye.", null));
        return root;
    }

    static void Wire(DialogueNode node, DialogueNode root, DialogueNode extra = null) {
        if (extra != null) node.options.Add(new DialogueOption("And...", extra));
        node.options.Add(new DialogueOption("Anything else?", root));
        node.options.Add(new DialogueOption("Bye.", null));
    }
}
