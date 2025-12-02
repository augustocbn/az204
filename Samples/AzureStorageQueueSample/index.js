const { QueueClient } = require("@azure/storage-queue");

const connectionString = "";
const queueName = "messages";

async function main(){

    const queueClient = new QueueClient(connectionString, queueName);
    await queueClient.sendMessage("Hello queue!");
    console.log("Mensagem enviada");


    console.log("lendo as mensagens...");
    const receivedMessage = await queueClient.receiveMessages();

    if(receivedMessage.receivedMessageItems.length > 0){

        const msg = receivedMessage.receivedMessageItems[0];

        console.log("mensagem recebida");
        console.log("Id:", msg.messageId);
        console.log("Text:", msg.messageText);

        //await queueClient.deleteMessage(msg.messageId, msg.popReceipt);
        //console.log("messagem apagada!!");
    }else{
        console.log("Nenhuma mensagem disponivel.");
    }
}

main().catch((err) => {
    console.log("Error:", err.message);
});