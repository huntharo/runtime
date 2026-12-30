// Stand-in database for ordersvc's net mode. No dependencies: rustc -O dbstub.rs
// Usage: dbstub DBFILE RECORD_BYTES BIND_ADDR:PORT
// Protocol: the client sends an 8-byte little-endian record index, the reply is that record (RECORD_BYTES bytes).
use std::io::{Read, Write};
use std::net::TcpListener;
use std::sync::Arc;

fn main() -> std::io::Result<()> {
    let args: Vec<String> = std::env::args().collect();
    let data = Arc::new(std::fs::read(&args[1])?);
    let record: usize = args[2].parse().expect("record bytes");
    let count = data.len() / record;
    assert!(count > 0, "empty database");
    let listener = TcpListener::bind(&args[3])?;
    eprintln!("dbstub: {count} records of {record} bytes on {}", args[3]);
    for stream in listener.incoming() {
        let mut stream = stream?;
        let data = data.clone();
        std::thread::Builder::new().stack_size(64 * 1024).spawn(move || {
            let _ = stream.set_nodelay(true);
            let mut query = [0u8; 8];
            while stream.read_exact(&mut query).is_ok() {
                let index = (u64::from_le_bytes(query) % count as u64) as usize;
                if stream.write_all(&data[index * record..(index + 1) * record]).is_err() {
                    break;
                }
            }
        })?;
    }
    Ok(())
}
