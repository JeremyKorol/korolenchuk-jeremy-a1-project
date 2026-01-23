//Sceneario one planning the heist
using System.ComponentModel.Design;

Console.WriteLine("You wake up and get up from your bed in you safe house.");
Console.WriteLine("You are and your friend Wade have been planning a heist to steal the museum's newest exhibit. The plan is perfect.");
Console.WriteLine("Then you realize you forgot to buy the rope you were going to use to sneak into the building. So you rush to the store");
Console.WriteLine("You get to the store conveertly labelled 'the heist store' You enter the building and enter the rope aisle but you have to make choice");
Console.WriteLine("If you wish to buy the 20 dollar premium rope type 'Premium Rope'");
Console.WriteLine("If you wish to buy 10 dollar the normal rope type 'Rope'");

//Read the players choice of rope
string rope = Console.ReadLine();
if (rope == "Premium Rope")
{
	Console.WriteLine("You grab your premium rope and run back to your safe house. As you enter your safe house you see Wade sitting there.");
	Console.WriteLine("'Ohhh you got the premium rope. You know that just its the same as the normal rope right?' Wade says");

}
else if (rope == "Rope")
{
	Console.WriteLine("You grab your normal rope and run back to your safe house. As you enter your safe house you see Wade sitting there.");
	Console.WriteLine("'Ohhh good you got the normal rope. Funny thing its actually the same as the premium rope. Smart move.' Wade says");
}
else
{
	Console.WriteLine("You get confused as to which rope you should buy and make it back to the safe house where you see Wade sitting there.");
	Console.WriteLine("'I knew you'd forget the rope don't bother figuring out which rope is which it'll work out in the end'");
}

//More story bits
Console.WriteLine("");
Console.WriteLine("'Anyway lets get going' Wade continues");
Console.WriteLine("You and Wade make it outside the museum and you throw your grappling hook through the open windows and get hold.");
Console.WriteLine("You both make it up through the window and get hold after sneaking and doing some cool flips you make it to the large door open.");
Console.WriteLine("You watch two guards walk out and scan their key cards closing the door and leave to patrol the rest of this building.");
Console.WriteLine("'Alright you go get the guard on the left I'll get the guard on the right' Wade says before sneaking off");
Console.WriteLine("If you wish to attempt to knock out the guard 'Knock Out'");
Console.WriteLine("if you wish to attempt to bribe the guard type 'Bribe'");

//reading a players decision to decide what to do
string choice1 = Console.ReadLine();
if (choice1 == "Knock Out")
{
	Console.WriteLine("You sneak up behind the guard and smash his head into the wall, knocking him out.");
}
else if (choice1 == "Bribe")
{
	Console.WriteLine("How much do you wish to bribe the guard with");
	int amount = int.Parse(Console.ReadLine());
	Console.WriteLine($"You walk up to the guard and offer {amount} dollars. The guard turns around and screams before passing out.");
}
else
{
	Console.WriteLine("You decide to not do anything as the guartd is old and you would feel bad if anything happened");
	Console.WriteLine("The guard not noticing the grappling hook on the ground trips and falls, kncoking himself out.");
}

//Story stuff
Console.WriteLine("");
Console.WriteLine("As the guard hits the floor you see a paper on the floor. The poor guard was one day away from retirement");
Console.WriteLine("and could be in danger");
Console.WriteLine("if you want to do the right thing and call an ambulence type 'Call'");
Console.WriteLine("if you don't type 'Don't Call'");

//Another decision code
string call = Console.ReadLine();
if (call == "Call")
{
	Console.WriteLine("You decide to call an ambulence for the poor guard but now your on a timer they now know");
	Console.WriteLine("someone has broken into building.");
}
else if (call == "Don't Call")
{
	Console.WriteLine("You give into your heartless criminal nature or realize that calling an ambulence");
	Console.WriteLine("would result in the cops coming and don't call.");
}
else
{
	Console.WriteLine("You don't know what to do and so you do nothing");
}

//Story stuff
Console.WriteLine("");
Console.WriteLine("Wade runs up with the other key card and you both scan the card and get into vault.");
Console.WriteLine("You enter the vault and see the 'macguffin' you walk over to grab it but Wade stops you.");
Console.WriteLine("'Wait it could have a pressure sensor. Here use this bag of sand to trick it'");
Console.WriteLine("To use the bag of sand type 'Bag'");
Console.WriteLine("To just grab the macguffin type 'Grab'");

//Another decision code
string grab = Console.ReadLine();
if (grab == "Bag")
{
	Console.WriteLine("You grab the bag of sand and expertly swap it out for the 'macguffin' but the alarm goes off");
}
else if (grab == "Grab")
{
	Console.WriteLine("You just grab the bag of sand this isn't a movie. The alarm goes off.");
}
else
{
	Console.WriteLine("While pondering over the answer Wade gets impatient and throws the bag of sand at the 'macguffin' kncoking it over");
	Console.WriteLine("The alarm goes off because his impatients");
}

//Story stuff
Console.WriteLine("");
Console.WriteLine("'The cops will be here any minute we gotta get out of here. We have two possible exits the sewers or the exit");
Console.WriteLine("To go through the sewers type 'Sewers'");
Console.WriteLine("To go through the vents type 'Vents'");

//Another decision code
string exit = Console.ReadLine();
if (exit == "Sewers")
{
	Console.WriteLine("You and Wade drop down into the sewer lid inside the vault and place it back in place.");
	Console.WriteLine("You keep walking until you find the next sewer lid. and make it your free. You pulled off the heist successfully.");
}
else if (exit == "Vents")
{
	Console.WriteLine("You and Wade climb into the vent and crawl through until you reach the end of the building and make it out.");
	Console.WriteLine("You pulled of the heist successfully");
}
else
{
	Console.WriteLine("You sit not being able to choose between the two equally successful options.");
	Console.WriteLine("The cops barge in and arrest you and Wade. Your indecision has cost you both");
}

//Story stuff
Console.WriteLine("");
Console.WriteLine("THE END");